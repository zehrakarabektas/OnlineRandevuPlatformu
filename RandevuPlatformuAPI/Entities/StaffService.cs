using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RandevuPlatformuAPI.Entities
{
    public class StaffService
    {
        public int StaffId { get; set; }
        public Staff Staff { get; set; }=null!;

        public int ServiceId { get; set; }
        public Service Services { get; set; }=null!;
        
        [Column(TypeName = "decimal(10, 2)")]
        public decimal? Price { get; set; }
    }
}