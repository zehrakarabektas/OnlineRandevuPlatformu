using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Dto.Staff;
using RandevuPlatformuUI.Dto.TimeOffs;
using RandevuPlatformuUI.Dto.WorkingHoursDto;

namespace RandevuPlatformuUI.Dto.StaffDto
{
    public class GetStaffCalendarDto :ListStaffDto
    {
        public List<GetStaffWorkingHoursDto> WorkingHours{get;set;}=new List<GetStaffWorkingHoursDto>();
        public List<GetTimeOffsDto> TimeOffs{get;set;}=new List<GetTimeOffsDto>();
        public string? TimeZone{get;set;}
        public double? UsedTimeOffsInYear{get;set;}
    }
}