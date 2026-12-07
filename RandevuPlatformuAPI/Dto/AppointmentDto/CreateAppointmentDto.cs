using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.AppointmentDto
{
    public class CreateAppointmentDto
    {
        public int BusinessId{get;set;}
        public int? ServiceId{get;set;}
        public int? StaffId{get;set;}
        public int? CustomerId{get;set;}
        public DateTime StartAT{get;set;}
        public DateTime EndAt{get;set;}
        public appointmentStatus Status{get;set;}
        public decimal Price{get;set;}
        
    }
}