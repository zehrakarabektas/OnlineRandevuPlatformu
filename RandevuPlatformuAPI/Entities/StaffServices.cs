using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RandevuPlatformuAPI.Entities
{
    public class StaffServices
    {
        public int StaffId { get; set; }
        public Staff Staff { get; set; }=null!;

        public int ServiceId { get; set; }
        public Services Services { get; set; }=null!;
    }
}