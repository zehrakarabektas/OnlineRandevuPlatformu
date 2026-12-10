using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.DiscountDto
{
    public class CreateDiscountDto
    {
        public int? ServiceId { get; set; }      
        public int Percent { get; set; }
        public string? Description { get; set; }
        public DateTime? EndAt { get; set; }
        public DiscountType Type { get; set; } = DiscountType.everyone;
    }
}