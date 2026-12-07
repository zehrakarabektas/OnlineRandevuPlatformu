using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Dto.Business;
using RandevuPlatformuUI.Dto.Staff;
using RandevuPlatformuUI.Dto.StaffDto;
using static RandevuPlatformuUI.Dto.Appointment.AppointmentBaseDto;

namespace RandevuPlatformuUI.Models.BusinessPanel
{
    public class BusinessCalendarViewModel
    {
        public BusinessSettingsDto Business{get;set;}=new BusinessSettingsDto();
        public List<GetStaffCalendarDto> Staff{get;set;}=new List<GetStaffCalendarDto>();
        public List<BusinessAppointmentDto> Appointment{get;set;}=new List<BusinessAppointmentDto>();


    }
}