using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Dto.User
{
    public class UpdateProfileDto
    {
        public string? FullName{get;set;}
        public string? Email{get;set;}
        public  string? CurrentPassword{get;set;}
    }
}