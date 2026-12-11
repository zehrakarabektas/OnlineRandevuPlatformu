using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Dto.Appointment
{
    public class AppointmentBaseDto
    {
        public class AppointmentsBaseDto
        {
            public int Id { get; set; }
            public DateTime StartAt { get; set; }
            public DateTime EndAt { get; set; }
            public string? Customer { get; set; }
            public string? Service { get; set; }
            public appointmentStatus Status { get; set; }
            
        }

        public class BusinessAppointmentDto : AppointmentsBaseDto
        {
            public int StaffId { get; set; }
            public string? Staff { get; set; }
            public string? Phone { get; set; }
            public decimal Price { get; set; }
            public string? StaffColor { get; set; }
            public SourceType Source{get;set;}
        }
        public class StaffAppointmentDto : AppointmentsBaseDto
        {
            public string? CustomerNote { get; set; }
            public string? StaffColor { get; set; }
        }
        public class CustomerAppointmentDto : AppointmentsBaseDto
        {
            public string? Adress { get; set; }
        }
    }
}