using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.PaginationDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Availability;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentDetailDto> AppointmentDetail(int businessId,int appointId,int? userId);
        Task<AppointmentSummaryDto> BusinessSummary(int businessid);
        Task<List<BusinessAppointmentDto>> ListBusinessAppointment(int businessId, DateTime? date, int? filterType, int? staffId);
        Task<List<StaffAppointmentDto>> ListStaffAppointment(int businessId,int staffId,DateTime? date,int? filterType);
        Task<PageResultDto<BusinessAppointmentDto>> BusinessAppoinment(int businessId,DateTime? datestart,DateTime? dateend,int? staffId,int? serviceId,appointmentStatus? status,int pageNumber);
        Task<CustomerAppointmentResultDto> CustomerAppointmentResult(string slug,Guid cancelToken);
        Task<List<TodayAppointmentDto>> TodayBusinessAppoinment(int businessId);
        Task<AvailabilityResult> CreateAppointment(int businessId,CreateAppointmentDto createAppointmentDto); //eskisi
        Task DeleteAppointment(int businessId,int appointmentId);
        Task UpdateStatusAppointment(int businessId,int appointmentId,appointmentStatus appointmentStatus);
        //Task<AvailabilityResult> UpdateApointment(int businessId,UpdateAppointmentDto updateAppointmentDto);
        Task CanceledBusinessAppointment(int businessId, int appointmentId);
        Task CanceledCustomerAppointment(string slug,Guid CancelToken);
        Task<AvailabilityResult> CreateAppointment2(int businessId, CreateAppointmentDto createAppointmentDto); // denenen bu 
    
    }
}