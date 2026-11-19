using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.TimeOffsDto;
using RandevuPlatformuAPI.Dto.WorkingHoursDto;

namespace RandevuPlatformuAPI.Dto.StaffDto
{
    public class GetStaffCalendarDto: ListStaffDto
    {
        public List<GetStaffWorkingHoursDto> WorkingHours{get;set;}=new List<GetStaffWorkingHoursDto>();
        public List<GetStaffTimeOffsDto> TimeOffs{get;set;}=new List<GetStaffTimeOffsDto>();

    }
}