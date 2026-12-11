using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.Login
{
    public class LoginResponseDto
    {
        public string? Token{get;set;}
        public string? FullName{get;set;}
        public int TokenTimeMinute{get;set;}
        public string? RefreshToken{get;set;}
    }
}