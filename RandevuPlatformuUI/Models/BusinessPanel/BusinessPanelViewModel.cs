using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Dto;
using RandevuPlatformuUI.Dto.Appointment;

namespace RandevuPlatformuUI.Models
{
    public class BusinessPanelViewModel
    {
        public AppointmentSummaryDto summary{get;set;}=new AppointmentSummaryDto();
        public List<TodayAppointmentListDto> todayAppointment{get;set;}=new List<TodayAppointmentListDto>();
    }
}