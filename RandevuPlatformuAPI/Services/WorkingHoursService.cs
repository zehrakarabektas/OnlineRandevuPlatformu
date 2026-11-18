using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.WorkingHoursDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class WorkingHoursService : IWorkingHoursService
    {
        private readonly ApiContext _context;

        public WorkingHoursService(ApiContext context)
        {
            _context = context;
        }

        public async Task CreateWorkingHours(int businessId, CreateWorkingHoursDto createWorkingHoursDto)
        {
            if(createWorkingHoursDto==null||businessId==0)
            {
                throw new NotImplementedException("Oluşturulcak çalışma saati bulunamadı.");
            
            }
            var workingHour= new WorkingHour
            {
                StaffId=createWorkingHoursDto.StaffId,
                DayOfWeek=createWorkingHoursDto.DayOfWeek,
                StartTime=createWorkingHoursDto.StartTime,
                EndTime=createWorkingHoursDto.EndTime
            };
            await _context.WorkingHours.AddAsync(workingHour);
            await _context.SaveChangesAsync();
        }

        public async Task<GetWorkingHoursDto> GetStaffWorkingHours(int businessId, int staffId)
        {
           
            throw new NotImplementedException("Çalışana ait çalışma saatleri bulunamadı!");
        }

        public async Task<List<GetWorkingHoursDto>> ListStaffWorkingHours(int businessId, int staffId)
        {
            var staff= await _context.Staff.FirstOrDefaultAsync(x=>x.BusinessId==businessId&&x.Id==staffId);
            if (staff != null)
            {
                return await _context.WorkingHours.Where(x=>x.StaffId==staffId)
                    .Select(x=> new GetWorkingHoursDto
                    {
                        Id=x.Id,
                        DayOfWeek=x.DayOfWeek,
                        StartTime=x.StartTime,
                        EndTime=x.EndTime
                    }).OrderBy(x => x.DayOfWeek).ThenBy(x => x.StartTime).ToListAsync();
            }
            throw new NotImplementedException("Çalışana ait çalışma saatleri bulunamadı!");
        }

        public async Task UpdateWorkingHoursAsync(int businessId, UpdateWorkingHoursDto updateWorkingHoursDto)
        {
            var workingHour=await _context.WorkingHours.FindAsync(updateWorkingHoursDto.Id);
            if(workingHour==null || workingHour.StaffId != updateWorkingHoursDto.StaffId)
            {
                throw new NotImplementedException("Çalışana ait güncellenecek çalışma saati bulunamadı!");
            }
            
            _context.Entry(workingHour).CurrentValues.SetValues(updateWorkingHoursDto);
            await _context.SaveChangesAsync();
        }
        public async Task AllUpdateWorkingHourAsync(int businessId, List<UpdateWorkingHoursDto> listworkingHours)
        {
            var staff= await _context.Staff.FirstOrDefaultAsync(x=>x.Id==listworkingHours.First().StaffId&& x.BusinessId==businessId);
            if(staff == null)
            {
                throw new NotImplementedException("Çalışan veya çalışana ait güncellenecek bilgi bulunamadı.");
            
            }
            var workingHours= await _context.WorkingHours.Where(x=>x.StaffId==staff.Id).ToListAsync();
                _context.WorkingHours.RemoveRange(workingHours);
                foreach(var workingHour in listworkingHours)
                {
                    var newWorkingHour= new WorkingHour
                    {
                        StaffId=staff.Id,
                        DayOfWeek=workingHour.DayOfWeek,
                        StartTime=workingHour.StartTime,
                        EndTime=workingHour.EndTime
                    };
                    await _context.WorkingHours.AddAsync(newWorkingHour);
                }
                await _context.SaveChangesAsync();
            
        }
    }
}