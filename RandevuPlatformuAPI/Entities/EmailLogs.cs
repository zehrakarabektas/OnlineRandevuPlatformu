using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RandevuPlatformuAPI.Entities
{
    public class EmailLogs
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Appointments")]
        public required string AppointmentId { get; set; }
        public Appointments Appointment { get; set; }=null!;

        public EmailLogType Type { get; set; }
        
        [EmailAddress]
        public  required string ToEmail { get; set; }
        public DateTime ScheduledAt { get; set; }
        public EmailLogStatus Status { get; set; }
        public DateTime? SentAt { get; set; }
        public int RetryCount { get; set; }
        public string? Error { get; set; }
    }
}