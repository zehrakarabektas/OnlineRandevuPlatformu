using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.StaffDto
{
    public class StaffSharedDto
    {
        public int Id{get;set;}
        public string? FullName{get;set;}
        public string? Title{get;set;}
        public string? Color{get;set;}
        public List<int> ServiceIds{get;set;}= new List<int>();
        public List<StaffServiceDto> Service{get;set;}= new List<StaffServiceDto>();
        public List<int> WorkingDays{get;set;}=new List<int>();
        public List<string> TimeOffDays{get;set;}=new List<string>();

    }
}