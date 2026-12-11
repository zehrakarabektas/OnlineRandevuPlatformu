using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.TimeOffsDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Availability;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface ITimeOffsService
    {
        Task<List<GetTimeOffsDto>> ListStaffTimeOffs(int businessId,int staffId);
        Task<AvailabilityResult> CreateTimeOffsAsync(int businessId,CreateTimeOffsDto createTimeOffsDto,int? userId);
        Task UpdateTimeOffsAsync(int businessId,UpdateTimeOffsDto updateTimeOffsDto);
        Task DeleteTimeOffsAsync(int businessId,int userId,int timeOffId);
        List<string> GetOffDates(IEnumerable<TimeOff> timeOffs, DateTime today,string timeZone);
        Task<AvailabilityResult> UpdateTimeOffsStatus(int businessId, UpdateTimeOffsStatusDto updateTimeOffsDto);
    }
}