using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.StaffDto
{
    public class UpdateStaffDto
    {
        public int Id{get;set;}
        public string? FullName{get;set;}
        public string? Title{get;set;}
        public string? Phone{get;set;}
        public string? Email{get;set;}
        public string? Color{get;set;}
        public bool IsUser{get;set;}
        
    }
}