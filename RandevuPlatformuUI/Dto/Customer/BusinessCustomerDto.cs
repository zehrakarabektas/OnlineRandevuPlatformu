using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Dto.Customer
{
    public class BusinessCustomerDto
    {
        public int Id{get;set;}
        public required string FullName{get;set;}
        public string? Phone{get;set;}
        public string? Email{get;set;}
        public int TotalAppointments{get;set;}
        public DateTime? LastAppointmentDate{get;set;}
        
    }
    
}