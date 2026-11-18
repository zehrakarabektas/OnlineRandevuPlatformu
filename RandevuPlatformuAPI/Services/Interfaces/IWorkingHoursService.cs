using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.WorkingHoursDto;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IWorkingHoursService
    {
        Task<List<GetWorkingHoursDto>> ListStaffWorkingHours(int businessId,int staffId);
        Task<GetWorkingHoursDto> GetStaffWorkingHours(int businessId,int staffId);
        Task CreateWorkingHours(int businessId,CreateWorkingHoursDto createWorkingHoursDto);
        Task UpdateWorkingHoursAsync(int businessId,UpdateWorkingHoursDto updateWorkingHoursDto);
        Task AllUpdateWorkingHourAsync(int businessId, List<UpdateWorkingHoursDto> listworkingHours);
    }
}