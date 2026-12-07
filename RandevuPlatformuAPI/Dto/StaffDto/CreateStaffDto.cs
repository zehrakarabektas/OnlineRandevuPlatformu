using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.StaffDto
{
    public class CreateStaffDto
    {
        public required string FullName{get;set;}
        public int BusinessId{get;set;}
        public string? Title{get;set;}
        public string? Phone{get;set;}
        public required string Email{get;set;}
        public string? Color{get;set;}
        public bool IsUser{get;set;}
    }
}