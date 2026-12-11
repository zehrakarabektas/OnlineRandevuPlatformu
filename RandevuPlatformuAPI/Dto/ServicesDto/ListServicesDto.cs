using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.ServicesDto
{
    public class ListServicesDto :ServiceDto
    {
        public int DurationMinutes{get;set;}
        public decimal Price {get;set;}
        public int totalStaff{get;set;}
        public string? Description {get;set;}

    }
}