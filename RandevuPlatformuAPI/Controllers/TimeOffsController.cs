using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.TimeOffsDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TimeOffsController : ControllerBase
    {
        private readonly ITimeOffsService _timeOffsService;

        public TimeOffsController(ITimeOffsService timeOffsService)
        {
            _timeOffsService = timeOffsService;
        }
        [HttpPost("/calisan/izinekle")]
        [Authorize(Roles ="1,2")]
        public async Task<IActionResult> CreateTimeOffs(CreateTimeOffsDto dto)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            int? userId = User.IsInRole("2") ? int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!) : null;
            dto.Status = User.IsInRole("1") ? TimeOffStatus.approved : TimeOffStatus.pending;
            var result = await _timeOffsService.CreateTimeOffsAsync(businessId, dto, userId);
            if (result.IsSuccess)
                return StatusCode(201);

            if(result.Code=="APPOINTMENT_CONFLICT"|| result.Code=="TIME_OFF_CONFLICT")
                return Conflict(result);

            return BadRequest(result);
        }
        [HttpGet("/calisan/izinler")]
        [Authorize(Roles ="1")]
        public async Task<IActionResult> GetTimeOffs(int staffId)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            var timeOffs=await _timeOffsService.ListStaffTimeOffs(businessId,staffId);
            return Ok(timeOffs);
        }
        [HttpDelete("/calisan/izin/sil")]
        [Authorize(Roles ="2")]
        public async Task<IActionResult> DeleteTimeOffsStaff(int timeOffsId)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            var userId=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            try
            {
                await _timeOffsService.DeleteTimeOffsAsync(businessId,userId,timeOffsId);
                return Ok("Başarılı bir şekilde silindi.");
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(new { message = e.Message });
            }
            catch(InvalidOperationException e)
            {
                return Conflict(new {message= e.Message});
            }
        }
        [HttpPatch("/calisan/izin/durumguncelle")]
        [Authorize(Roles ="1")]
        public async Task<IActionResult> UpdateTimeOffsStatus(UpdateTimeOffsStatusDto dto)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            var result=await _timeOffsService.UpdateTimeOffsStatus(businessId,dto);
             
            if (result.IsSuccess)
                return Ok();

            if(result.Code=="APPOINTMENT_CONFLICT"|| result.Code=="TIME_OFF_CONFLICT")
                return Conflict(result);

            return BadRequest(result);
            
        }
    }
}