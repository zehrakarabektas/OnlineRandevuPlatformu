using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Models.Appointment
{
    public class AppointmentsBaseViewModel
    {
        public int Id{get;set;}
        public DateTime StartAt{get;set;}
        public DateTime EndAt{get;set;}
        public string? Customer{get;set;}
        public string? Service{get;set;}
        public int Status {get;set;}
    }

    public class BusinessAppointmentViewModel : AppointmentsBaseViewModel
    {
        public string? Staff{get;set;}
        public string? Phone{get;set;}
        public decimal Price{get;set;}
        public string? StaffColor{get;set;}
    }
    public class StafAppointmentViewModel: AppointmentsBaseViewModel
    {
        public string? CustomerNote{get;set;}
        public string? StaffColor{get;set;}
    }
    public class CustomerAppointmentViewModel: AppointmentsBaseViewModel
    {
        public string? Adress{get;set;}
    }
}