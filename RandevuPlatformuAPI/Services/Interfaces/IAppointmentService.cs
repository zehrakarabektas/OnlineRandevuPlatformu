using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentDetailDto> AppointmentDetail(int appointId);
        Task<AppointmentSummaryDto> BusinessSummary(int businessid);
        Task<List<BusinessAppointmentDto>> ListBusinessAppointment(int businessId, DateTime? date, int? filterType, int? staffId);
        Task<List<StafAppointmentDto>> ListStaffAppointment(int staffId,DateTime? date,int? filterType);
        Task<List<BusinessAppointmentDto>> BusinessAppoinment(int businessId,DateTime? datestart,DateTime? dateend,int? staffId,int? serviceId,appointmentStatus? status);
        Task<CustomerAppointmentDto> CustomerAppointmentResult(string slug,Guid cancelToken);
        Task<List<TodayAppointmentDto>> TodayBusinessAppoinment(int businessId);
    
    }
}