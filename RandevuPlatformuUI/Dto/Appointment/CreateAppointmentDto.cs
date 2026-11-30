using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Dto.Appointment
{
    public class CreateAppointmentDto
    {
        public int ServiceId{get;set;}
        public int? StaffId{get;set;}
        public DateTime StartAt{get;set;}
        public string? CustomerName{get;set;}
        public string? Phone{get;set;} 
        public string? Email{get;set;}
        public string? CustomerNote{get;set;}
        public SourceType Source{get;set;}
        
    
    }
}