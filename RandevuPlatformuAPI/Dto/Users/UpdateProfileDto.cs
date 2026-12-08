using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.Users
{
    public class UpdateProfileDto
    {
        public string? FullName{get;set;}
        public string? Email{get;set;}
        public  string? CurrentPassword{get;set;}
    }
}