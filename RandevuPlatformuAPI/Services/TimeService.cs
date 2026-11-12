using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Services
{
    public class TimeService
    {
        public (DateTime start, DateTime end) GetWeekDay(DateTime date,int filtreType)
        {
            int today=(int) date.DayOfWeek;
            var x=0;

            if(filtreType==0)
            {
                DateTime start = date.Date;
                DateTime end = start.AddDays(1).AddTicks(-1);
                return (start,end);
            }
            
            if (date.DayOfWeek == DayOfWeek.Sunday)
            {
                x=6;
            }
            else
            {
                x=(int)today-1;
            }

            DateTime weekStart= date.AddDays(-x);
            DateTime weekEnd = weekStart.AddDays(7);
            
            return (weekStart, weekEnd);
        }

    }
}