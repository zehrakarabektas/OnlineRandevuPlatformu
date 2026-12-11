using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Dto.DiscountDto;
using RandevuPlatformuUI.Dto.Service;
using RandevuPlatformuUI.Dto.Staff;

namespace RandevuPlatformuUI.Dto.Appointment
{
    public class AppointmentPageDto
    {
        
        public string? BusinessName{get;set;}
        public string? Adress{get;set;}
        public string? Phone{get;set;}
        public List<ListServicesDto> Services{get;set;}=new List<ListServicesDto>();
        public List<StaffSharedDto> Staff{get;set;}=new List<StaffSharedDto>();
        public List<GetDiscountDto> Discounts{get;set;}=new();
    
    }
}