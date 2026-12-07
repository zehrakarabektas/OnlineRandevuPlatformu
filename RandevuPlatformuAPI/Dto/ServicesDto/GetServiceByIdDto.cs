using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.StaffDto;

namespace RandevuPlatformuAPI.Dto.ServicesDto
{
    public class GetServiceByIdDto: ServiceDto
    {
        public string? Description { get; set; }
        public int? DurationMinutes { get; set; }
        public int? BufferMinutes { get; set; }
        public decimal? Price { get; set; }
        //public List<int> StaffIds{get;set;}=new List<int>();
        public  List<StaffServiceDto> StaffServices{get;set;}=new List<StaffServiceDto>();

        public bool IsActive{get;set;}
    }
}