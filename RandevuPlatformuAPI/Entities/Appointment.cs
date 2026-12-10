using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RandevuPlatformuAPI.Entities;
using System.Data;

namespace RandevuPlatformuAPI.Entities
{
    public class Appointment
    {
        public int Id { get; set; }

        //ForeignKey("Businesses")]
        public int BusinessId { get; set; }
        public Business Business { get; set; } = null!;

        public int StaffId { get; set; }
        public Staff Staff { get; set; } = null!;

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        //[ForeignKey("Services")]
        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;

        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public appointmentStatus Status { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }
        public SourceType Source { get; set; }
        [MaxLength(500)]
        public string? CustomerNotes { get; set; }
        public Guid CancelToken { get; set; } = Guid.NewGuid();
        public DateTime? CancelledAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        //ödül indirim uygulandı mı parametre
        public int? RewardDiscountRate { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; }=null!;

        public IList<EmailLog> mailLogs { get; set; } = new List<EmailLog>();


    }
}