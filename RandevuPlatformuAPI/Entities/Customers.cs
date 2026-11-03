using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RandevuPlatformuAPI.Entities
{
    public class Customers
    {
        [Key]
        public int Id { get; set; }
        
        [ForeignKey("Businesses")]
        public int BusinessId { get; set; }
        public Businesses Business { get; set; }=null!;

        public required string FullName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        public required string Phone { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<Appointments> Appointments { get; set; }=new List<Appointments>();
    }
}