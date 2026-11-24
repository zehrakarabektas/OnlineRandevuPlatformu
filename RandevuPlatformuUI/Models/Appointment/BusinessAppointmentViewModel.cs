using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Dto.PaginationDto;
using RandevuPlatformuUI.Dto.Service;
using RandevuPlatformuUI.Dto.ServiceDto;
using RandevuPlatformuUI.Dto.Staff;
using RandevuPlatformuUI.Dto.StaffDto;
using static RandevuPlatformuUI.Dto.Appointment.AppointmentBaseDto;

namespace RandevuPlatformuUI.Models.Appointment
{
    public class BusinessAppointmentViewModel
    {
        public List<GetStaffCalendarDto> Staff{get;set;}=new List<GetStaffCalendarDto>();
        public PageResultDto<BusinessAppointmentDto> Appointment{get;set;}=new PageResultDto<BusinessAppointmentDto>();

    }
}