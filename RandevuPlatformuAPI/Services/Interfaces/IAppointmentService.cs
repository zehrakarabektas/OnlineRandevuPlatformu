using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Availability;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentDetailDto> AppointmentDetail(int businessId,int appointId);
        Task<AppointmentSummaryDto> BusinessSummary(int businessid);
        Task<List<BusinessAppointmentDto>> ListBusinessAppointment(int businessId, DateTime? date, int? filterType, int? staffId);
        Task<List<StafAppointmentDto>> ListStaffAppointment(int staffId,DateTime? date,int? filterType);
        Task<List<BusinessAppointmentDto>> BusinessAppoinment(int businessId,DateTime? datestart,DateTime? dateend,int? staffId,int? serviceId,appointmentStatus? status);
        Task<CustomerAppointmentDto> CustomerAppointmentResult(string slug,Guid cancelToken);
        Task<List<TodayAppointmentDto>> TodayBusinessAppoinment(int businessId);

        Task<AvailabilityResult> CreateAppointment(int businessId,CreateAppointmentDto createAppointmentDto);
        Task DeleteAppointment(int businessId,int appointmentId);
        Task UpdateStatusAppointment(int businessId,int appointmentId,appointmentStatus appointmentStatus);
        //Task<AvailabilityResult> UpdateApointment(int businessId,UpdateAppointmentDto updateAppointmentDto);
    
    }
}