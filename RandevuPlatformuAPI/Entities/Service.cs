using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RandevuPlatformuAPI.Entities
{
    public class Service
    {
        [Key]
        public int Id { get; set; }
        
        [ForeignKey("Business")]
        public int BusinessId { get; set; }
        public Business Business { get; set; }=null!;
        [MaxLength(150)]
        public required string Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
        public int DurationMinutes { get; set; }
        public int BufferMinutes { get; set; }=0;
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }
        public bool IsActive { get; set; }=true;
        public DateTime CreatedAt { get; set; }=DateTime.UtcNow;
        public IList<StaffService> StaffServices { get; set; }=new List<StaffService>();
        public IList<Appointment> Appointments { get; set; }=new List<Appointment>();
    }
}