using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.ServicesDto
{
    public class ListServicesDto
    {
        public int Id{get;set;}
        public required string ServicesName {get;set;}
        public int DurationMinutes{get;set;}
        public decimal Price {get;set;}
        public int totalStaff{get;set;}
        public bool IsActive{get;set;}

    }
}