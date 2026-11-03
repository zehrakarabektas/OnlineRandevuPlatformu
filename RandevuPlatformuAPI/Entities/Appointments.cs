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
        [Key]
        public int Id { get; set; }
        
        //ForeignKey("Businesses")]
        public int BusinessId { get; set; }
        public Businesses Business { get; set; }=null!;

        //[ForeignKey("Staff")]
        public int StaffId { get; set; }
        public Staff Staff { get; set; }=null!;

        //[ForeignKey("Customers")]
        public int CustomerId { get; set; }
        public Customers Customer { get; set; }=null!;

        //[ForeignKey("Services")]
        public int ServiceId { get; set; }
        public Services Service { get; set; }=null!;

        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; } 
        public appointmentStatus Status { get; set; }
        public decimal Price { get; set; }
        public SourceType Source { get; set; }
        public string? CustomerNotes { get; set; }
        public Guid CancelToken { get; set; }
        public DateTime? CancelledAt { get; set; }
        public DateTime CreatedAt { get; set; }
        [Timestamp]
        public required byte[] RowVersion { get; set; }
        
        public ICollection<EmailLogs> mailLogs { get; set; }=new List<EmailLogs>();


    }
}