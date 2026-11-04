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
        [Phone][MaxLength(20)]
        public string? Phone { get; set; }

        [EmailAddress][MaxLength(100)]
        public string? Email { get; set; }
        [MaxLength(300)]
        public string? Address { get; set; }
        [MaxLength(50)]
        public required string TimeZone { get; set; }
        public int SlotMinutes { get; set; }
        public int CancelLimitHours { get; set; }
        public bool IsActive { get; set; }=true;
        public DateTime CreatedAt { get; set; }

        public IList<Appointments> Appointments { get; set; }=new List<Appointments>();
        public IList<Users> Users{ get; set; }=new List<Users>();
        public IList<Staff> Staff { get; set; }=new List<Staff>();
         public IList<Services> Services { get; set; }=new List<Services>();
        public IList<Customers> Customers { get; set; }=new List<Customers>();
        
    }
}