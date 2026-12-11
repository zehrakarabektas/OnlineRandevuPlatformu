using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.Users;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.BusinessDto
{
    public class CreateBusinessDto
    {
        public required string Name {get; set;}
        public required string Url {get; set;}
        public string? ePosta {get; set;}
        public string? Phone {get; set;}

        public required CreateUsersDto user{get;set;}

    }
}