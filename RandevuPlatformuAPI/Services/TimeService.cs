using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Templates;

namespace RandevuPlatformuAPI.Services
{
    public class TimeService
    {
        public (DateTime start, DateTime end) GetWeekDay1(DateTime date,int filtreType)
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
        public (DateTime start, DateTime end) GetWeekDay(DateTime date,int filtreType,string timeZone)
        {
            var today=date.ToLocal(timeZone);
            var x=0;

            if(filtreType==0)
            {
                DateTime start = today.Date;
                DateTime end = start.AddDays(1).AddTicks(-1);
                return (start.ToUtc(timeZone),end.ToUtc(timeZone));
            }
            
            if (today.DayOfWeek == DayOfWeek.Sunday)
            {
                x=6;
            }
            else
            {
                x=(int)today.DayOfWeek-1;
            }

            DateTime weekStart= today.Date.AddDays(-x);
            DateTime weekEnd = weekStart.AddDays(7);
            
            return (weekStart.ToUtc(timeZone), weekEnd.ToUtc(timeZone));
        }

    }
}