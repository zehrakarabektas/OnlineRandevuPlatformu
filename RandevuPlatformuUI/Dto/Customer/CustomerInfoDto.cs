using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static RandevuPlatformuUI.Dto.Appointment.AppointmentBaseDto;

namespace RandevuPlatformuUI.Dto.Customer
{
    public class CustomerInfoDto
    {
        public int CustomerId{get;set;}
        public string? FullName{get;set;}
        public string? Phone{get;set;}
        public string? Email{get;set;}
        public string? Notes{get;set;}
    }
    public class CustomerDetailDto:CustomerInfoDto
    {
        public List<BusinessAppointmentDto> LastAppointment{get;set;} =new();
        public int NotComingCount{get;set;}
         public int TotalCount{get;set;}
        public int CancelledCount{get;set;}
        
    }
    
}