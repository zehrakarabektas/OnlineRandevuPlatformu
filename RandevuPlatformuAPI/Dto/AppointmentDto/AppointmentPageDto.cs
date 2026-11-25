using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.ServicesDto;
using RandevuPlatformuAPI.Dto.StaffDto;

namespace RandevuPlatformuAPI.Dto.AppointmentDto
{
    public class AppointmentPageDto
    {
        public string? BusinessName{get;set;}
        public string? Adress{get;set;}
        public string? Phone{get;set;}
        public List<ListServicesDto> Services{get;set;}=new List<ListServicesDto>();
        public List<StaffSharedDto> Staff{get;set;}=new List<StaffSharedDto>();
    }
}