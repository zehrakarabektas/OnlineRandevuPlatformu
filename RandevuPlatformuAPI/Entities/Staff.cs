using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RandevuPlatformuAPI.Entities
{
    public class Staff
    {
        public int Id { get; set; }

        public int? BusinessId { get; set; }
        public Business? Business { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        [MaxLength(100)]
        public required string FullName { get; set; }
        [MaxLength(100)]
        public string? Title { get; set; }
        [MaxLength(20)]
        public string? Phone { get; set; }
        [EmailAddress][MaxLength(150)]
        public string? Email { get; set; }
        [Column(TypeName="char(7)")]
        public required string Color { get; set; }
        public bool IsActive { get; set; }=true;
        public DateTime CreatedAt { get; set; }=DateTime.UtcNow;

        public IList<StaffService> StaffServices { get; set; }=new List<StaffService>();
        public IList<WorkingHour> WorkingHours { get; set; }=new List<WorkingHour>();
        public IList<TimeOff> TimeOffs { get; set; }=new List<TimeOff>();
        public IList<Appointment> Appointments { get; set; }=new List<Appointment>();
    }
}