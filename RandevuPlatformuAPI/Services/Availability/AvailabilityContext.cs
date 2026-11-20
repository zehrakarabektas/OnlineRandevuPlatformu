using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Services.Availability
{
    public class AvailabilityContext
    {
        public int BusinessId{get;set;}
        public int StaffId{get;set;}
        public DateTime StartAt{get;set;}
        public DateTime EndAt{get;set;}
        //public int BufferMinutes{get;set;}
        //public int DurationMinutes{get;set;}
        public string? TimeZone{get;set;} // business time
        public int? AppointmentId{get;set;}// guncelleme
        public int? TimeOffId{get;set;}// guncelleme
    }
}