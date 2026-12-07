using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.ServicesDto;

namespace RandevuPlatformuAPI.Dto.StaffDto
{
    public class ListStaffDto
    {
        public int Id{get;set;}
        public string? FullName{get;set;}
        public string? Title{get;set;}
        public List<ServiceDto> Service{get;set;}=new List<ServiceDto>();
        public bool IsActive{get;set;}
         public string? Color{get;set;}

    }
    public class GetStaffDto:ListStaffDto
    {
        public string? Phone{get;set;}
        public string? Email{get;set;}
        public bool IsUser{get;set;}
       
        
    }
}