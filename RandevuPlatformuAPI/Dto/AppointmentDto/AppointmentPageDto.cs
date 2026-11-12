using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.ServicesDto;

namespace RandevuPlatformuAPI.Dto.AppointmentDto
{
    public class AppointmentPageDto
    {
        public string? BusinessName{get;set;}
        public string? Adress{get;set;}
        public string? Phone{get;set;}
        public List<ListServicesDto> Services{get;set;}=new List<ListServicesDto>();
    }
}