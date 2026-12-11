using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.TimeOffsDto
{
    public class UpdateTimeOffsStatusDto
    {
        public int Id{get;set;}
        public TimeOffStatus Status{get;set;}
    }
}