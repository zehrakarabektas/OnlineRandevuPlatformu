using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }
        [HttpGet("/panel")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<AppointmentSummaryDto>> BusinessSummaryAsync()
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var summary=await _appointmentService.BusinessSummary(businessId);
            return Ok(summary);
        }
        
        [HttpGet("/panel/bugun")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<TodayAppointmentDto>> TodayBusinessAppointmentAsync()
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var summary=await _appointmentService.TodayBusinessAppoinment(businessId);
            return Ok(summary);
        }

        [HttpGet("/randevu-detail")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<AppointmentDetailDto>> GetAppointmentDetail(int appointId)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            var result=await _appointmentService.AppointmentDetail(businessId,appointId);
            return Ok(result);
        }
        
        [HttpGet("/panel/takvim")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<List<BusinessAppointmentDto>>> BusinesAppointmentList(DateTime? date, int? filter, int? staffId)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var result = await _appointmentService.ListBusinessAppointment(businessId, date, filter, staffId);
            return Ok(result);
            
        }
        [HttpGet("/takvimim")]
        [Authorize(Roles ="manager,staff")]
        public async Task<ActionResult<List<BusinessAppointmentDto>>> StaffAppointmentList(DateTime? date,int? filter)
        {
            var userId= int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result= await _appointmentService.ListStaffAppointment(userId,date,filter);
            return Ok(result);
            
        }

        [HttpGet("/panel/randevular")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<List<BusinessAppointmentDto>>> BusinessAppointment(DateTime? datestart, DateTime? dateend, int? staffId, int? serviceId, appointmentStatus? status)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var result=await _appointmentService.BusinessAppoinment(businessId,datestart,dateend,staffId,serviceId,status);
            return Ok(result);
        }

        [HttpGet("/{url_adi}/randevu/{cancelToken}")]
        [AllowAnonymous]
        public async Task<ActionResult<CustomerAppointmentDto>> CustomerAppointment(string url_adi,Guid cancelToken)
        {
            var result=await _appointmentService.CustomerAppointmentResult(url_adi,cancelToken);
            return Ok(result);
        }

        
        

    }
}