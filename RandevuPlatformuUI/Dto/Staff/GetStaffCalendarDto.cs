using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Dto.Staff;
using RandevuPlatformuUI.Dto.TimeOffsDto;
using RandevuPlatformuUI.Dto.WorkingHoursDto;

namespace RandevuPlatformuUI.Dto.StaffDto
{
    public class GetStaffCalendarDto :ListStaffDto
    {
        public List<GetStaffWorkingHoursDto> WorkingHours{get;set;}=new List<GetStaffWorkingHoursDto>();
        public List<GetStaffTimeOffsDto> TimeOffs{get;set;}=new List<GetStaffTimeOffsDto>();

    }
}