using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.TimeOffsDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Availability;
using RandevuPlatformuAPI.Services.Interfaces;
using RandevuPlatformuAPI.Templates;

namespace RandevuPlatformuAPI.Services
{
    public class TimeOffsService : ITimeOffsService
    {
        private readonly ApiContext _context;
        private readonly IAvailabilityChains _timeoffs;

        public TimeOffsService(ApiContext context, IAvailabilityChains timeoffs)
        {
            _context = context;
            _timeoffs = timeoffs;
        }
        public async Task<AvailabilityResult> CreateTimeOffsAsync(int businessId, CreateTimeOffsDto createTimeOffsDto,int? userId)
        {
            var staff= await _context.Staff.Include(x=>x.Business)
                    .WhereIf(userId.HasValue,x=>x.UserId==userId)
                    .WhereIf(!userId.HasValue, x => x.Id == createTimeOffsDto.StaffId)
                    .FirstOrDefaultAsync(x=>x.BusinessId==businessId);
            if (staff == null || staff.Business==null)
            {
                throw new KeyNotFoundException("İzin oluşturulacak çalışan bulunamadı.");
            }
            var availability= new AvailabilityContext
            {
                BusinessId=businessId,
                StaffId=staff.Id,
                StartAt=createTimeOffsDto.StartAt.ToUtc(staff.Business.TimeZone),
                EndAt=createTimeOffsDto.EndAt.ToUtc(staff.Business.TimeZone),
                TimeZone=staff.Business.TimeZone, 
            };
            using var transaction=await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Staff.FromSqlInterpolated($"Select * From Staff with (UPDLOCK,HOLDLOCK,NoWait) Where Id={availability.StaffId}").FirstAsync();
                var availabilityResult=await _timeoffs.TimeOffAsync(availability);
                if (availabilityResult.IsSuccess == false)
                {
                    return availabilityResult;
                }
                var timeOffs=new TimeOff
                {
                    StaffId=staff.Id,
                    StartAt=availability.StartAt,
                    EndAt=availability.EndAt,
                    Reason=createTimeOffsDto.Reason,
                    Status=createTimeOffsDto.Status
                };
                await _context.TimeOffs.AddAsync(timeOffs);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return AvailabilityResult.Success();
                
            }catch(Exception ex) when (ex.GetBaseException() is SqlException { Number: 1205 or 1222})
            {
                return AvailabilityResult.Fail("TIME_OFF_CONFLICT", "Bu sırada takvimde bir değişiklik oldu, tekrar deneyin.");
            }
           
        }
        public async Task<AvailabilityResult> CreateTimeOffsAsync2(int businessId, CreateTimeOffsDto createTimeOffsDto,int? userId)
        {
            var staff= await _context.Staff.Include(x=>x.Business)
                    .WhereIf(userId.HasValue,x=>x.UserId==userId)
                    .WhereIf(!userId.HasValue, x => x.Id == createTimeOffsDto.StaffId)
                    .FirstOrDefaultAsync(x=>x.BusinessId==businessId);
            if (staff == null || staff.Business==null)
            {
                throw new KeyNotFoundException("İzin oluşturulacak çalışan bulunamadı.");
            }
            var availability= new AvailabilityContext
            {
                BusinessId=businessId,
                StaffId=staff.Id,
                StartAt=createTimeOffsDto.StartAt.ToUtc(staff.Business.TimeZone),
                EndAt=createTimeOffsDto.EndAt.ToUtc(staff.Business.TimeZone),
                TimeZone=staff.Business.TimeZone, 
            };
            using var transaction=await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            await _context.Database.ExecuteSqlRawAsync("SET DEADLOCK_PRIORITY LOW");
            try
            {
                var availabilityResult=await _timeoffs.TimeOffAsync(availability);
                  
                if (availabilityResult.IsSuccess == false)
                {
                    return availabilityResult;
                }
                var timeOffs=new TimeOff
                {
                    StaffId=staff.Id,
                    StartAt=availability.StartAt,
                    EndAt=availability.EndAt,
                    Reason=createTimeOffsDto.Reason,
                    Status=createTimeOffsDto.Status
                };//await Task.Delay(8000); 
                await _context.TimeOffs.AddAsync(timeOffs);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return AvailabilityResult.Success();
                
            }catch(Exception ex) when (ex.GetBaseException() is SqlException { Number: 1205 })
            {
                return AvailabilityResult.Fail("TIMEOFF_CONFLICT", "Bu sırada takvimde bir değişiklik oldu, tekrar deneyin.");
            }
            finally
            {
                await _context.Database.ExecuteSqlRawAsync("SET DEADLOCK_PRIORITY NORMAL");
            }
        }

        public async Task DeleteTimeOffsAsync(int businessId,int userId,int timeOffId)
        {
            var timeOff= await _context.TimeOffs.Include(x=>x.Staff).Where(x=>x.Staff.BusinessId==businessId    
                && x.Staff.UserId==userId
                && x.Id==timeOffId &&x.Status==TimeOffStatus.pending).ExecuteDeleteAsync();
            if (timeOff == 1)
            {
                return;
            }
            else 
            {
                var t= await _context.TimeOffs.Include(x=>x.Staff).AnyAsync(x=>x.Staff.BusinessId==businessId    
                    && x.Staff.UserId==userId && x.Id==timeOffId );
                if (!t)
                {
                    throw new KeyNotFoundException("İzin bulunamadı.");
                }
                else
                {
                    throw new InvalidOperationException("Onaylı veya reddedilmiş bir izin iptal edilemez.");
                }
            }
            
        }

        public async Task<List<GetTimeOffsDto>> ListStaffTimeOffs(int businessId, int staffId)
        { 
            var staff= await _context.Staff.Include(x=>x.Business).FirstOrDefaultAsync(x=>x.Id==staffId && x.BusinessId==businessId);
            if (staff == null || staff.Business==null)
            {
                throw new KeyNotFoundException("İşletmeye ait çalışan bulunamadı.");
            }
            var localToday = DateTime.UtcNow.ToLocal(staff.Business.TimeZone).Date;   
            var cutoffUtc = localToday.ToUtc(staff.Business.TimeZone);          
            return await _context.TimeOffs.Where(x=>x.StaffId==staffId && x.EndAt>= cutoffUtc).Select(x=> new GetTimeOffsDto
            {
                Id=x.Id,
                StaffId=x.StaffId,
                StartAt = x.StartAt.ToLocal(staff.Business.TimeZone),
                EndAt = x.EndAt.ToLocal(staff.Business.TimeZone),
                Reason=x.Reason,
                Status=x.Status
            }).ToListAsync();
        }

        public async Task UpdateTimeOffsAsync(int businessId, UpdateTimeOffsDto updateTimeOffsDto)
        {
            var timeOff= await _context.TimeOffs.FirstOrDefaultAsync(x=>x.Staff.BusinessId==businessId && x.Id==updateTimeOffsDto.Id);
            if (timeOff == null)
            {
                throw new KeyNotFoundException("Çalışana ait izin bulunamadı.");
            }
            _context.Entry(timeOff).CurrentValues.SetValues(updateTimeOffsDto);
            await _context.SaveChangesAsync();
        }
        public List<string> GetOffDates(IEnumerable<TimeOff> timeOffs, DateTime today,string timeZone)
        {
            var timeoffday= new List<string>();
            var lastDay= today.AddDays(30);
            foreach(var timeoff in timeOffs)
            {
                var start=timeoff.StartAt.ToLocal(timeZone);
                var end=timeoff.EndAt.ToLocal(timeZone);
                var day = start.Date;
                while (day< end)
                {
                    var boolday= start <= day && end >= day.AddDays(1);
                    var inDay= day<lastDay && day>=today;

                    if(boolday&& inDay)
                    {
                        timeoffday.Add(day.ToString("yyyy-MM-dd"));
                    }
                    day = day.AddDays(1);
                    
                }
            }
            return timeoffday.Distinct().ToList();
        }

        public async Task<AvailabilityResult> UpdateTimeOffsStatus(int businessId, UpdateTimeOffsStatusDto updateTimeOffsDto)
        {
            var timeOff= await _context.TimeOffs.Include(x=>x.Staff).ThenInclude(x=>x.Business).FirstOrDefaultAsync(x=>x.Id==updateTimeOffsDto.Id&& x.Staff.BusinessId==businessId);
            if (timeOff == null)
            {
                throw new KeyNotFoundException("Çalışana ait izin bulunamadı.");
            }
            else if (updateTimeOffsDto.Status == TimeOffStatus.rejected)
            {
               timeOff.Status=updateTimeOffsDto.Status;
               await _context.SaveChangesAsync();
               return AvailabilityResult.Success();
            }
            else if(updateTimeOffsDto.Status==TimeOffStatus.approved)
            {
                using var trancastion=await  _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                await _context.Database.ExecuteSqlRawAsync("SET DEADLOCK_PRIORITY LOW");
                try
                {
                    var availability= new AvailabilityContext
                    {
                        BusinessId=businessId,
                        StaffId=timeOff.StaffId,
                        StartAt=timeOff.StartAt,
                        EndAt=timeOff.EndAt,
                        TimeZone=timeOff.Staff.Business?.TimeZone, 
                    };
                    var availabilityResult=await _timeoffs.TimeOffAsync(availability);
                          
                    if (availabilityResult.IsSuccess == false)
                    {
                        return availabilityResult;
                    }
                    timeOff.Status=updateTimeOffsDto.Status;
                    await _context.SaveChangesAsync();
                    await trancastion.CommitAsync();
                    return AvailabilityResult.Success();
                }catch(Exception ex) when (ex.GetBaseException() is SqlException { Number: 1205 })
                {
                    return AvailabilityResult.Fail("TIMEOFF_CONFLICT", "Bu sırada takvimde bir değişiklik oldu, tekrar deneyin.");
                }
                finally
                {
                    await _context.Database.ExecuteSqlRawAsync("SET DEADLOCK_PRIORITY NORMAL");
                }
                 
            }
            else
               return AvailabilityResult.Fail("INVALID_STATUS", "Geçersiz izin durumu.");
        }
        
    }  
}