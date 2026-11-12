using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Models
{
    public class BusinessSummaryViewModel
    {
        public int TodayAppointment{get;set;}
        public int WeekAppointment{get;set;}
        public int WeekCanceledAppointmentTotal{get;set;}
        public decimal EstimatedRenevue{get;set;}
    
    }
}