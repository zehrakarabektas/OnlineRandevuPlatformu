using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.TimeOffsDto;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles ="manager")]
    public class TimeOffsController : ControllerBase
    {
        private readonly ITimeOffsService _timeOffsService;

        public TimeOffsController(ITimeOffsService timeOffsService)
        {
            _timeOffsService = timeOffsService;
        }
        [HttpPost("/calisan/izinekle")]
        public async Task<IActionResult> CreateTimeOffs(CreateTimeOffsDto dto)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var result= await _timeOffsService.CreateTimeOffsAsync(businessId,dto);
            if (result.IsSuccess)
                return StatusCode(201);

            if(result.Code=="APPOINTMENT_CONFLICT"|| result.Code=="TIME_OFF_CONFLICT")
                return Conflict(result);

            return BadRequest(result);
        }
        [HttpGet("/calisan/izinler")]
        public async Task<IActionResult> GetTimeOffs(int staffId)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            var timeOffs=await _timeOffsService.ListStaffTimeOffs(businessId,staffId);
            return Ok(timeOffs);
        }
        [HttpDelete("/calisan/izin/sil")]
        public async Task<IActionResult> DeleteTimeOffs(int timeOffsId)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            await _timeOffsService.DeleteTimeOffsAsync(businessId,timeOffsId);
            return Ok("Başarılı bir şekilde silindi.");
            
        }
    }
}