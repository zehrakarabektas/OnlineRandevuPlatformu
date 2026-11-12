using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }
        [HttpGet("/panel")]
        public async Task<ActionResult<AppointmentSummaryDto>> BusinessSummaryAsync(int id)
        {
            var summary=await _appointmentService.BusinessSummary(id);
            return Ok(summary);
        }
        [HttpGet("/panel/bugun")]
        public async Task<ActionResult<TodayAppointmentDto>> TodayBusinessAppointmentAsync(int id)
        {
            var summary=await _appointmentService.TodayBusinessAppoinment(id);
            return Ok(summary);
        }

        [HttpGet("/randevu-detail")]
        public async Task<ActionResult<AppointmentDetailDto>> GetAppointmentDetail(int id)
        {
            var result=await _appointmentService.AppointmentDetail(id);
            return Ok(result);
        }
        
        [HttpGet("/panel/takvim")]
        public async Task<ActionResult<List<BusinessAppointmentDto>>> BusinesAppointmentList(int id, DateTime? date, int? filter, int? staffId)
        {
            var result = await _appointmentService.ListBusinessAppointment(id, date, filter, staffId);
            return Ok(result);
            
        }
        [HttpGet("/takvimim")]
        public async Task<ActionResult<List<BusinessAppointmentDto>>> StaffAppointmentList(int id,DateTime? date,int? filter)
        {
            var result= await _appointmentService.ListStaffAppointment(id,date,filter);
            return Ok(result);
            
        }

        [HttpGet("/panel/randevular")]
        public async Task<ActionResult<List<BusinessAppointmentDto>>> BusinessAppointment(int businessId, DateTime? datestart, DateTime? dateend, int? staffId, int? serviceId, appointmentStatus? status)
        {
            var result=await _appointmentService.BusinessAppoinment(businessId,datestart,dateend,staffId,serviceId,status);
            return Ok(result);
        }
        [HttpGet("/{url_adi}/randevu/{cancelToken}")]
        public async Task<ActionResult<CustomerAppointmentDto>> CustomerAppointment(string url_adi,Guid cancelToken)
        {
            var result=await _appointmentService.CustomerAppointmentResult(url_adi,cancelToken);
            return Ok(result);
        }

        
        

    }
}