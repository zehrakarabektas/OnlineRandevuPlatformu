using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace RandevuPlatformuAPI.Entities  
{
    public class Businesses
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(150)]
        public required string Name { get; set; }
        
        [MaxLength(100)]
        public required string Slug { get; set; }
        [Phone]
        public string? Phone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Address { get; set; }
        public required string TimeZone { get; set; }
        public int SlotMinutes { get; set; }
        public int CancelLimitHours { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<Appointments> Appointments { get; set; }=new List<Appointments>();
        public ICollection<Users> Users{ get; set; }=new List<Users>();
        public ICollection<Staff> Staff { get; set; }=new List<Staff>();
         public ICollection<Services> Services { get; set; }=new List<Services>();
        public ICollection<Customers> Customers { get; set; }=new List<Customers>();
        
    }
}