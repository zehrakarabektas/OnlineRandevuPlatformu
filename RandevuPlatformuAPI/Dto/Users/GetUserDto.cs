using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.Users
{
    public class GetUserDto
    {
        public string? BusinessName{get;set;}
        public string? Slug{get;set;}
        public string? UserName{get;set;}
    }
}