using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RandevuPlatformuAPI.Entities
{
    public class Services
    {
        [Key]
        public int Id { get; set; }
        
        [ForeignKey("Businesses")]
        public int BusinessId { get; set; }
        public Businesses Business { get; set; }=null!;

        public required string Name { get; set; }
        public string? Description { get; set; }
        public int DurationMinutes { get; set; }
        public int BufferMinutes { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<StaffServices> StaffServices { get; set; }=new List<StaffServices>();
        public ICollection<Appointments> Appointments { get; set; }=new List<Appointments>();
    }
}