using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Dto
{
    public class StaffServiceDto
    {
        public int ServiceId { get; set; }
        public int StaffId { get; set; }
        public decimal? Price { get; set; }
    }
}