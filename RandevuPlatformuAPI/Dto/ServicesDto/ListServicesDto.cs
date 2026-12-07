using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.ServicesDto
{
    public class ListServicesDto
    {
        public required string ServicesName {get;set;}
        public int DurationMinutes{get;set;}
        public int Price {get;set;}
        public int totalStaff{get;set;}
        public bool IsActive{get;set;}


    }
}