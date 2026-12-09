using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Entities
{
    public class Discount
    {
        public int Id{get;set;}
        public int BusinessId{get;set;}
        public Business Business { get; set; } = null!;
        public int? ServiceId{get;set;}
        public Service? Service{ get; set; }
        public int Percent{get;set;}
        [MaxLength(100)]
        public string? Description{get;set;}
        public DateTime? EndAt{get;set;}
        public DiscountType Type{get;set;}=DiscountType.everyone;
        public DateTime CreateAt{get;set;}=DateTime.UtcNow;
        public bool IsActive{get;set;}=true;
    }
}