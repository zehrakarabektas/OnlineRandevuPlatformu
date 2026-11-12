using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.HomeDto
{
    public class LoginRequestDto
    {
        public required string Email{ get; set;}
        public required string Password{get; set;}
        
    }
}