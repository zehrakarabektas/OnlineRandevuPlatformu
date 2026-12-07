using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Net.Http.Headers;

namespace RandevuPlatformuAPI.Dto.Users
{
    public class CreateUsersDto
    {
        public required string FullName{get;set;}
        public required string Password{get;set;}
        public required string Email{get; set;}
    }
}