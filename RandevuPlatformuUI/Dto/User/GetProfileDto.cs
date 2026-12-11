using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Dto.User
{
    public class GetProfileDto
    {
        public required string BusinessName{get;set;}
        public required string FullName{get;set;}
        public required string Email{get;set;}
        public string? Title{get;set;}
        
    }
}