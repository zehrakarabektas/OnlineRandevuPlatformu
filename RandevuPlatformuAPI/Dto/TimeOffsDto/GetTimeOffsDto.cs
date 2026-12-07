using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.TimeOffsDto
{
    public class GetTimeOffsDto
    {
        public int Id{get;set;}
        public int StaffId{get;set;}
        public DateTime StartAt{get;set;}
        public DateTime EndAt{get;set;}
        public string? Reason{get;set;}
        public TimeOffStatus Status{get;set;}
        
    }
}