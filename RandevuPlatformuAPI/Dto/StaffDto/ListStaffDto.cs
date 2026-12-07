using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.ServicesDto;

namespace RandevuPlatformuAPI.Dto.StaffDto
{
    public class ListStaffDto
    {
        public string? FullName{get;set;}
        public string? Title{get;set;}
        public List<ServiceDto> Service{get;set;}
        public bool IsActive{get;set;}

    }
    public class GetStaffDto:ListStaffDto
    {
        public int Id{get;set;}
        public string? Phone{get;set;}
        public string? Email{get;set;}
        public string? Color{get;set;}
        
    }
}