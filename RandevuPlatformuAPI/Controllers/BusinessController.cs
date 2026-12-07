using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.BusinessDto;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusinessController : ControllerBase
    {
        private readonly IBusinessService _businessService;

        public BusinessController(IBusinessService businessService)
        {
            _businessService = businessService;
        }
        [HttpGet("/panel/ayarlar")]
        public async Task<ActionResult<BusinessSettingsDto>> GetBusinessSettings(int businessId)
        {
            var businessSettings= await _businessService.GetBusinessAsync(businessId);
            return Ok(businessSettings);
        }

        [HttpGet("/{url_adi}")]
        public async Task<ActionResult<List<AppointmentPageDto>>> ListAppointment(string url_adi)
        {
            var result= await _businessService.BusinessAppointmentPage(url_adi);
            return Ok(result);
        }
    }
}