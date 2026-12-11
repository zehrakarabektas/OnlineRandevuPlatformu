using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Dto.ServiceDto;
using RandevuPlatformuUI.Dto.Staff;

namespace RandevuPlatformuUI.Dto.Service
{
    public class UpdateServiceDto:ServiceBaseDto
    {
        public string? Description { get; set; }
        public int? DurationMinutes { get; set; }
        public int? BufferMinutes { get; set; }
        public decimal? Price { get; set; }
        public List<StaffServiceDto> StaffServices { get; set; }=new List<StaffServiceDto>();
    }
}