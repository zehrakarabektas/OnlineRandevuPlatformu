using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace RandevuPlatformuAPI.Entities  
{
    public class Business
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
        public required string TimeZone { get; set; }="Europe/Istanbul";
        public int SlotMinutes { get; set; }=15;
        public int CancelLimitHours { get; set; }=2;
        public bool IsActive { get; set; }=true;
        public DateTime CreatedAt { get; set; }=DateTime.UtcNow;
        //sonradan eklenen ödül indirim parametreleri
        public bool RewardEnabled { get; set; } = false;
        public int RewardEveryNthAppointment { get; set; } = 10;
        public int RewardDiscountRate { get; set; } = 10;

        public IList<Appointment> Appointments { get; set; }=new List<Appointment>();
        public IList<User> Users{ get; set; }=new List<User>();
        public IList<Staff> Staff { get; set; }=new List<Staff>();
         public IList<Service> Services { get; set; }=new List<Service>();
        public IList<Customer> Customers { get; set; }=new List<Customer>();
        
    }
}