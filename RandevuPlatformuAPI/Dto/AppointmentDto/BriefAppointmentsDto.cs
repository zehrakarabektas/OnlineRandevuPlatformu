using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.AppointmentDto
{
    public class BriefAppointmentsDto
    {
        public string Date{get; set;}
        public string? Customer {get;set;}
        public string? Phone{get; set;}
        public string? Service{get;set;}
        public string? Staff{get; set;}
        public decimal Price{get;set;}
        public appointmentStatus Status {get;set;}
        

    }
}