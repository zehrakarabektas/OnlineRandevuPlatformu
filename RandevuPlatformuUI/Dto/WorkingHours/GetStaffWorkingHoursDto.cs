using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Dto.WorkingHoursDto
{
    public class GetStaffWorkingHoursDto
    {
        public DayOfWeek DayOfWeek{get;set;}
        public TimeOnly StartTime{get;set;}
        public TimeOnly EndTime{get;set;}
    }
}