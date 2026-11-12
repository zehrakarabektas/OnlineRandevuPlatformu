using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Models
{
    public class BusinessPanelViewModel
    {
        public AppointmentSummaryViewModel summary{get;set;}=new AppointmentSummaryViewModel();
        public List<TodayAppointmentListViewModel> todayAppointment{get;set;}=new List<TodayAppointmentListViewModel>();
    }
}