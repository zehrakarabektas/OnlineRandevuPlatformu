using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.PaginationDto;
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
        private readonly IBusinessService _businessService;

        public AppointmentController(IAppointmentService appointmentService, IBusinessService businessService)
        {
            _appointmentService = appointmentService;
            _businessService = businessService;
        }

        [HttpGet("/panel")]
        [Authorize(Roles = "1")]
        public async Task<ActionResult<AppointmentSummaryDto>> BusinessSummaryAsync()
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var summary=await _appointmentService.BusinessSummary(businessId);
            return Ok(summary);
        }
        
        [HttpGet("/panel/bugun")]
        [Authorize(Roles = "1")]
        public async Task<ActionResult<TodayAppointmentDto>> TodayBusinessAppointmentAsync()
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var summary=await _appointmentService.TodayBusinessAppoinment(businessId);
            return Ok(summary);
        }

        [HttpGet("/randevu-detail")]
        [Authorize(Roles = "1,2")]
        public async Task<ActionResult<AppointmentDetailDto>> GetAppointmentDetail(int appointId)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            int? userId = null;                     
            if(User.IsInRole("staff")){
                userId= int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            }
            var result=await _appointmentService.AppointmentDetail(businessId,appointId,userId);
            return Ok(result);
        }
        
        [HttpGet("/panel/takvim")]
        [Authorize(Roles = "1")]
        public async Task<ActionResult<List<BusinessAppointmentDto>>> BusinesAppointmentList(DateTime? date, int? filter, int? staffId)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var result = await _appointmentService.ListBusinessAppointment(businessId, date, filter, staffId);
            return Ok(result);
            
        }
        [HttpGet("/takvimim")]
        [Authorize(Roles ="1,2")]
        public async Task<ActionResult<List<BusinessAppointmentDto>>> StaffAppointmentList(DateTime? date,int? filter)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            var userId= int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result= await _appointmentService.ListStaffAppointment(businessId,userId,date,filter);
            return Ok(result);
            
        }

        [HttpGet("/panel/randevular")]
        [Authorize(Roles = "1")]
        public async Task<ActionResult<PageResultDto<BusinessAppointmentDto>>> BusinessAppointment(DateTime? datestart, DateTime? dateend, int? staffId, int? serviceId, appointmentStatus? status,int? pageNumber)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var result=await _appointmentService.BusinessAppoinment(businessId,datestart,dateend,staffId,serviceId,status,pageNumber?? 1);
            return Ok(result);
        }

        [HttpGet("/{url_adi}/randevu/{cancelToken}")]
        [AllowAnonymous]
        public async Task<ActionResult<CustomerAppointmentResultDto>> CustomerAppointment(string url_adi,Guid cancelToken)
        {
            var result=await _appointmentService.CustomerAppointmentResult(url_adi,cancelToken);
            return Ok(result);
        }

        [HttpPatch("/randevu/guncelle")]
        [Authorize(Roles ="1,2")]
        public async Task<IActionResult> UpdateAppointmentStatus(int appointmentId,appointmentStatus status)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            await _appointmentService.UpdateStatusAppointment(businessId,appointmentId,status);
            return Ok("Randevu durumu başarılı şekilde güncellendi.");
            
        }
        [HttpPatch("/randevu/iptal")]
        [Authorize(Roles ="1,2")]
        public async Task<IActionResult> CancelledAppointmentStatus(int appointmentId)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            try
            {
                await _appointmentService.CanceledBusinessAppointment(businessId,appointmentId);
                return Ok("Randevu başarılı şekilde iptal edildi.");
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new {message=ex.Message});
            }
            
        }
        [HttpPatch("/randevu/iptalet")]
        [AllowAnonymous]
        public async Task<IActionResult> CancelledAppointmentStatusByCustomer(string slug,Guid CancelToken)
        {
            try
            {
                await _appointmentService.CanceledCustomerAppointment(slug,CancelToken);
                return Ok("Randevu başarılı şekilde iptal edildi.");
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new {message=ex.Message});
            }
            
        }
        [HttpPost("/randevu/ekle")]
        [Authorize(Roles ="1,2")]
        public async Task<IActionResult> CreateAppointmentManager(CreateAppointmentDto createAppointmentDto)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            createAppointmentDto.Source = SourceType.manuelPanel;

            try
            {
                var result=await _appointmentService.CreateAppointment2(businessId,createAppointmentDto);
                if (!result.IsSuccess)
                {
                    return Conflict(new { message = result.Message });
                }
                return Ok("Randevu başarılı şekilde oluşturuldu.");
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
    
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
        [HttpPost("/randevu/olustur")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateAppointmentCustomer(String slug,CreateAppointmentDto createAppointmentDto)
        {
            try
            { 
                var businessId= await _businessService.GetBusinessIdAsync(slug);
                createAppointmentDto.Source=SourceType.customerPage;
                var result=await _appointmentService.CreateAppointment2(businessId,createAppointmentDto);
                if (!result.IsSuccess)
                {
                    return Conflict(new { message = result.Message });
                }
                return Ok(result);
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            
        }

    }
}