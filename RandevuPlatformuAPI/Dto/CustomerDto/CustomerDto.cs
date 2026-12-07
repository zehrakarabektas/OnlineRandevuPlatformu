using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.CustomerDto
{
    public class CustomerDto
    {
        public string FullName{get;set;}
        public int Phone{get;set;}
        public string ePosta{get;set;}
        public int TotalAppointments{get;set;}
        public DateTime LastAppointmentDate{get;set;}
        
    }
}