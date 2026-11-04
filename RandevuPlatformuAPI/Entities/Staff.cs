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
        public Businesses? Business { get; set; }

        public int? UserId { get; set; }
        public Users? User { get; set; }

        [MaxLength(100)]
        public required string FullName { get; set; }
        [MaxLength(100)]
        public string? Title { get; set; }
        [MaxLength(20)]
        public string? Phone { get; set; }
        [EmailAddress][MaxLength(150)]
        public string? Email { get; set; }
        [MaxLength(7)]
        public char Color { get; set; }
        public bool IsActive { get; set; }=true;
        public DateTime CreatedAt { get; set; }

        public IList<StaffServices> StaffServices { get; set; }=new List<StaffServices>();
        public IList<WorkingHours> WorkingHours { get; set; }=new List<WorkingHours>();
        public IList<TimeOffs> TimeOffs { get; set; }=new List<TimeOffs>();
        public IList<Appointments> Appointments { get; set; }=new List<Appointments>();
    }
}