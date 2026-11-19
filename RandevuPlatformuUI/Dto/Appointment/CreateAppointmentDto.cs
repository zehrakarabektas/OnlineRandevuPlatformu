using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Dto.Appointment
{
    public class CreateAppointmentDto
    {
        public int BusinessId{get;set;}
        public int StaffId{get;set;}
        public int ServiceId{get;set;}
        public int CustomerId{get;set;}
        public DateTime StartAt{get;set;}
        public string? Phone{get;set;}
        public string? CustomerNote{get;set;}
    }
}