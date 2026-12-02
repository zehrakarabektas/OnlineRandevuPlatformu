using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.WorkingHoursDto;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WorkingHoursController : ControllerBase
    {
        private readonly IWorkingHoursService _workingHourService;

        public WorkingHoursController(IWorkingHoursService workingHourService)
        {
            _workingHourService = workingHourService;
        }

        [HttpGet("/panel/calisan/calismasaatleri")]
        public async Task<ActionResult<List<GetWorkingHoursDto>>> GetListWorkingHours(int staffId)
        {
            var businesId= int.Parse(User.FindFirstValue("businessId")!);
            var workingHours=await _workingHourService.ListStaffWorkingHours(businesId,staffId);
            return Ok(workingHours);
        }
        [HttpPut("/panel/calisan/calismasaatleri/guncelle")]
        [Authorize(Roles ="1")]
        public async Task<IActionResult> UpdateWorkingHours(List<UpdateWorkingHoursDto> workingHoursDto)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            await _workingHourService.AllUpdateWorkingHourAsync(businessId,workingHoursDto);
            return Ok("Başarılı bir şekilde güncellendi.");
        }
        
    }
}