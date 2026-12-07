using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.ServicesDto
{
    public class UpdateServiceDto:ServiceDto
    {
        public string? Description { get; set; }
        public int? DurationMinutes { get; set; }
        public int? BufferMinutes { get; set; }
        public decimal? Price { get; set; }
        public List<StaffServiceDto> StaffServices { get; set; }=new List<StaffServiceDto>();
    }
}