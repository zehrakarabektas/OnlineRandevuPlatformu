using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace RandevuPlatformuAPI.Entities
{
    public class TimeOff
    {
        public int Id { get; set; }
        
        public int StaffId { get; set; }
        public Staff Staff { get; set; }=null!;
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        
        [MaxLength(200)]
        public string? Reason { get; set; }
        public DateTime CreatedAt { get; set; }=DateTime.UtcNow;
        public TimeOffStatus Status{get;set;}
    }
}