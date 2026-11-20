using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.TimeOffsDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Availability;
using RandevuPlatformuAPI.Services.Interfaces;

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

        public async Task<AvailabilityResult> CreateTimeOffsAsync(int businessId, CreateTimeOffsDto createTimeOffsDto)
        {
            var staff= await _context.Staff.Include(x=>x.Business).FirstOrDefaultAsync(x=>x.Id==createTimeOffsDto.StaffId&& x.BusinessId==businessId);
            if (staff == null || staff.Business==null)
            {
                throw new NotImplementedException("İzi oluşturulacak çalışan bulunamadı.");
            }
            var availability= new AvailabilityContext
            {
                BusinessId=businessId,
                StaffId=staff.Id,
                StartAt=createTimeOffsDto.StartAt,
                EndAt=createTimeOffsDto.EndAt,
                TimeZone=staff.Business.TimeZone,

                
            };
            var availabilityResult=await _timeoffs.TimeOffAsync(availability);
            if (availabilityResult.IsSuccess == false)
            {
                return availabilityResult;
            }
            var timeOffs=new TimeOff
            {
                StaffId=staff.Id,
                StartAt=createTimeOffsDto.StartAt,
                EndAt=createTimeOffsDto.EndAt,
                Reason=createTimeOffsDto.Reason,
            };
            await _context.TimeOffs.AddAsync(timeOffs);
            await _context.SaveChangesAsync();
            return AvailabilityResult.Success();
            
        }

        public async Task DeleteTimeOffsAsync(int businessId,int timeOffId)
        {
            var timeOff= await _context.TimeOffs.Include(x=>x.Staff).FirstOrDefaultAsync(x=>x.Staff.BusinessId==businessId && x.Id==timeOffId);
            if (timeOff == null)
            {
                throw new NotImplementedException("Çalışana ait izin bulunamadı.");
            }
            _context.TimeOffs.Remove(timeOff);
            await _context.SaveChangesAsync();
            
        }

        public async Task<List<GetTimeOffsDto>> ListStaffTimeOffs(int businessId, int staffId)
        { 
            var staff= await _context.Staff.Include(x=>x.Business).FirstOrDefaultAsync(x=>x.Id==staffId && x.BusinessId==businessId);
            if (staff == null || staff.Business==null)
            {
                throw new NotImplementedException("İşletmeye ait çalışan bulunamadı.");
            }
            var tz = TimeZoneInfo.FindSystemTimeZoneById(staff.Business?.TimeZone ?? "Europe/Istanbul");
            var localToday = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz).Date;   // İstanbul'da bugün 00:00
            var cutoffUtc  = TimeZoneInfo.ConvertTimeToUtc(localToday, tz);               // aynı anın UTC karşılığı
            return await _context.TimeOffs.Where(x=>x.StaffId==staffId && x.EndAt>= cutoffUtc).Select(x=> new GetTimeOffsDto
            {
                Id=x.Id,
                StaffId=x.StaffId,
                StartAt=TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.StartAt, staff.Business.TimeZone),
                EndAt=TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.EndAt, staff.Business.TimeZone),
                Reason=x.Reason,
            }).ToListAsync();
        }

        public async Task UpdateTimeOffsAsync(int businessId, UpdateTimeOffsDto updateTimeOffsDto)
        {
            var timeOff= await _context.TimeOffs.FirstOrDefaultAsync(x=>x.Staff.BusinessId==businessId && x.Id==updateTimeOffsDto.Id);
            if (timeOff == null)
            {
                throw new NotImplementedException("Çalışana ait izin bulunamadı.");
            }
            _context.Entry(timeOff).CurrentValues.SetValues(updateTimeOffsDto);
            await _context.SaveChangesAsync();
        }
    }
}