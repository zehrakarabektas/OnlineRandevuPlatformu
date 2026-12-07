using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto.ServicesDto
{
    public class UpdateServiceDto
    {
        public int Id{get;set;}
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? DurationMinutes { get; set; }
        public int? BufferMinutes { get; set; }
        public decimal? Price { get; set; }
        public List<int> StaffIds { get; set; }=new();
        public bool IsActive{get;set;}
    }
}