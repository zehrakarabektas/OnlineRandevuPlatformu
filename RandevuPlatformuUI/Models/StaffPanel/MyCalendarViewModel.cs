using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Dto.Business;
using RandevuPlatformuUI.Dto.StaffDto;
using static RandevuPlatformuUI.Dto.Appointment.AppointmentBaseDto;

namespace RandevuPlatformuUI.Models.StaffPanel
{
    public class MyCalendarViewModel
    {
        public GetStaffCalendarDto Staff{get;set;}=new GetStaffCalendarDto();
        public List<StaffAppointmentDto> Appointment{get;set;}=new List<StaffAppointmentDto>();

    }
}