using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.BusinessDto;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BusinessController : ControllerBase
    {
        private readonly IBusinessService _businessService;

        public BusinessController(IBusinessService businessService)
        {
            _businessService = businessService;
        }
        [HttpGet("/panel/ayarlar")]
        [Authorize(Roles = "1")]
        public async Task<ActionResult<BusinessSettingsDto>> GetBusinessSettings()
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var businessSettings= await _businessService.GetBusinessAsync(businessId);
            return Ok(businessSettings);
        }

        [HttpGet("/{url_adi}")]
        [AllowAnonymous]
        public async Task<ActionResult<List<AppointmentPageDto>>> ListAppointment(string url_adi)
        {
            var result= await _businessService.BusinessAppointmentPage(url_adi);
            return Ok(result);
        }
        [HttpGet("/{url_adi}/randevusaatleri")]
        [AllowAnonymous]
        public async Task<ActionResult<List<string>>> ListAppointmentHours(string url_adi,int serviceId,int staffId,DateOnly date)
        {
            var result= await _businessService.BusinessAppointmentHour(url_adi,serviceId,staffId,date);
            return Ok(result);
        }
        [HttpPut("/panel/ayarlar/guncelle")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> UpdateBusinessSettings(UpdateBusinessSettingsDto updateBusinessSettingsDto)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            await _businessService.UpdateBusinessAsync(businessId,updateBusinessSettingsDto);
            return Ok("İşletme ayarları başarıyla güncellendi.");
            
        }
    }
}