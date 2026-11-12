using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Models.ServiceViewModel
{
    public class ServiceBaseViewModel
    {
        public int Id{get;set;}
        public required string Name{get;set;}
        public bool IsActive{get;set;}
        
    }
}