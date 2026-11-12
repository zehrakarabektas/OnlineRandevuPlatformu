using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Models
{
    public class AppointmentSummaryViewModel
    {
        public string? TimeZoneInfo{get;set;}
        public int TodayAppointmentTotal{get;set;}
        public int WeekAppointmentTotal{get;set;}
        public int WeekCanceledAppointmentTotal{get;set;}
        public decimal EstimatedRenevue{get;set;}
        
    }
}