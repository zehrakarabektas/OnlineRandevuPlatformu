using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.AppointmentDto
{
    public class CustomerAppointmentResultDto
    {
        public string? Busines{get;set;}
        public DateTime StartAt{get;set;}
        public DateTime EndAt{get;set;}
        public string? Service{get;set;}
        public decimal? Price{get;set;}
        public int Minutes{get;set;}
        public string? Staff{get;set;}
        public string? Adress{get;set;}
        public DateTime LastCanceledDate{get;set;}
        public string? CustomerEmail{get;set;}
        public appointmentStatus Status{get;set;}
    
    }
}