using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Dto.Appointment
{
    public class TodayAppointmentListDto
    {
        public DateTime StartAt{get;set;}
        public DateTime EndAt{get;set;}
        public string? Customer{get;set;}
        public string? Phone{get;set;}
        public string? Service{get;set;}
        public string? Staff{get;set;}
        public int Status{get;set;}
    }
}