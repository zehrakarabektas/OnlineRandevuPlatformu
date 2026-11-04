using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Entities
{
    public class Appointments
    {
        public int Id { get; set; }
        
        //ForeignKey("Businesses")]
        public int BusinessId { get; set; }
        public Businesses Business { get; set; }=null!;

        public int StaffId { get; set; }
        public Staff Staff { get; set; }=null!;

        public int CustomerId { get; set; }
        public Customers Customer { get; set; }

        //[ForeignKey("Services")]
        public int ServiceId { get; set; }
        public Services Service { get; set; }

        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; } 
        public appointmentStatus Status { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }
        public SourceType Source { get; set; }
        [MaxLength(500)]
        public string? CustomerNotes { get; set; }
        public Guid CancelToken { get; set; }
        public DateTime? CancelledAt { get; set; }
        public DateTime CreatedAt { get; set; }
        [Timestamp]
        public required byte[] RowVersion { get; set; }
        
        public IList<EmailLogs> mailLogs { get; set; }=new List<EmailLogs>();


    }
}