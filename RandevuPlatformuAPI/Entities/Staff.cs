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
        [Key]
        public int Id { get; set; }

        [ForeignKey("Businesses")]
        public int BusinessId { get; set; }
        public Businesses Business { get; set; }=null!;

        [ForeignKey("Users")]
        public int UserId { get; set; }
        public Users User { get; set; }=null!;
        public required string FullName { get; set; }
        public string? Title { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public char Color { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<StaffServices> StaffServices { get; set; }=new List<StaffServices>();
        public ICollection<WorkingHours> WorkingHours { get; set; }=new List<WorkingHours>();
        public ICollection<TimeOffs> TimeOffs { get; set; }=new List<TimeOffs>();
        public ICollection<Appointments> Appointments { get; set; }=new List<Appointments>();
    }
}