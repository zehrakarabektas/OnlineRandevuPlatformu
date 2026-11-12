using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.WorkingHoursDto
{
    public class GetWorkingHoursDto
    {
        public int StaffId{get;set;}
        public DayOfWeek DayOffWeeks{get;set;}
        public TimeOnly StartTime{get;set;}
        public TimeOnly EndTime{get;set;}
    }
}