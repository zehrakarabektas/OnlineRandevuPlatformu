using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Identity.Client;
using Microsoft.Net.Http.Headers;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.Users
{
    public class CreateUsersDto
    {
        public required string FullName{get;set;}
        public int BusinessId{get;set;}
        public string? Password{get;set;}
        public required string Email{get; set;}
        public UserRole Role{get;set;}=UserRole.staff;
        
    }
}