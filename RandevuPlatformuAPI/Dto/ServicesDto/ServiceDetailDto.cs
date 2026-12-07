using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.ServicesDto
{
    public class ServiceDetailDto
    {
        public int Id{get;set;}
        public required string Name{get;set;}
        public string? Desciription{get;set;}
        public int DurationMinutes{get;set;}
        public int BufferMinutes{get;set;}
        public decimal Price{get;set;}
        public bool IsActive{get;set;}
        public List<int> Staffs{get;set;} //staffdto yazcaz
    }
}