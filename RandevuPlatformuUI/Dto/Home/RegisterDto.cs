using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Dto.User;

namespace RandevuPlatformuUI.Dto
{
    public class RegisterDto
    {
        public required string Name{get;set;}
        public required string Url{get;set;}
        public required UserCreateDto User{get;set;}
        

    }
}