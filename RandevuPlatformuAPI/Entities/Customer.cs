using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace RandevuPlatformuAPI.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        
        public int BusinessId { get; set; }
        public Business Business { get; set; }=null!;
        [MaxLength(100)]
        public required string FullName { get; set; }

        [EmailAddress][MaxLength(150)]
        public string? Email { get; set; }

        [Phone][MaxLength(20)]
        public required string Phone { get; set; }
        [MaxLength(500)]
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }=DateTime.UtcNow;

        public IList<Appointment> Appointments { get; set; }=new List<Appointment>();
    }
}