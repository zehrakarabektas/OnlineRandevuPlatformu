using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.AppointmentDto
{
    public class BriefAppointmentsdTO
    {
        public DateTime Date{get; set;}
        public string Customer {get;set;}
        public int Phone{get; set;}
        public string Service{get;set;}
        public string Staff{get; set;}
        public appointmentStatus Status {get;set;}
        

    }
}