using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.WorkingHoursDto
{
    public class GetWorkingHoursDto
    {
        public int Id{get;set;}
        public int StaffId{get;set;}
        public DayOfWeek DayOfWeek{get;set;}
        public TimeOnly StartTime{get;set;}
        public TimeOnly EndTime{get;set;}
    }
}