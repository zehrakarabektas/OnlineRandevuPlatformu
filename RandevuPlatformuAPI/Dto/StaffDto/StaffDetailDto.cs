using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.TimeOffsDto;
using RandevuPlatformuAPI.Dto.WorkingHoursDto;

namespace RandevuPlatformuAPI.Dto.StaffDto
{
    public class StaffDetailDto
    {
        public int Id{get;set;}
        public List<GetWorkingHoursDto> WorkingHours{get;set;}=new ();
        public List<GetTimeOffsDto> TimeOffs{get;set;}=new ();

    }
}