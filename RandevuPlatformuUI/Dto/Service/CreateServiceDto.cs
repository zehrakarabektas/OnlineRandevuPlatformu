using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Dto.Service
{
    public class CreateServiceDto
    {
        public string? Name{get;set;}
        public string? Description{get;set;}
        public int DurationMinutes{get;set;}
        public int BufferMinutes{get;set;}
        public decimal Price{get;set;}
        public List<int> StaffIds{get;set;}=new List<int>();

    }
}