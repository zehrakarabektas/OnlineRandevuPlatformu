using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Models
{
    public class UserCreateViewModel
    {
        public required string FullName{get;set;}
        public required string Email{get;set;}
        public required string Phone{get;set;}
        public required string Password{get;set;}
    }
}