using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Dto
{
    public class LoginResponseDto
    {
        public required string token{get;set;}
        public required string fullName{get;set;}
        public int tokenTimeMinute{get;set;}
        public required string refreshToken{get;set;}

    }
}