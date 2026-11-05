using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.StaffDto
{
    public class StaffDto
    {
        public required string FullName{get;set;}
        public string? Title{get;set;}
        public bool IsActive{get;set;}
        
    }
}