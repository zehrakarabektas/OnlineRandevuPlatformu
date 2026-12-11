using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Dto.ServiceDto;

namespace RandevuPlatformuUI.Dto.Service
{
    public class ListServicesDto :ServiceBaseDto
    {
        public int DurationMinutes{get;set;}
        public decimal Price {get;set;}
        public int totalStaff{get;set;}
        public string? Description {get;set;}

    }
}