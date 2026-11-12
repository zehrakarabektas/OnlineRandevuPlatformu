using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Models
{
    public class RegisterViewModel
    {
        public required string Name{get;set;}
        public required string Url{get;set;}
        public required UserCreateViewModel User{get;set;}
        

    }
}