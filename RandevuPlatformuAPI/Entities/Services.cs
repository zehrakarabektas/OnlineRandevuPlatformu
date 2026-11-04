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
        [MaxLength(150)]
        public required string Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
        public int DurationMinutes { get; set; }
        public int BufferMinutes { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public IList<StaffServices> StaffServices { get; set; }=new List<StaffServices>();
        public IList<Appointments> Appointments { get; set; }=new List<Appointments>();
    }
}