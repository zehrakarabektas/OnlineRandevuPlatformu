using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.StaffDto;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles ="manager")]
    public class StaffController : ControllerBase
    {
        private readonly IStaffServices _staffServices;

        public StaffController(IStaffServices staffServices)
        {
            _staffServices = staffServices;
        }

        [HttpGet("/panel/calisanlar")]
        [AllowAnonymous]
        public async Task<ActionResult<List<ListStaffDto>>> BusinessStaffList()
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var result= await _staffServices.GetAllStaffAsync(businessId);
            return Ok(result);
        }
        [HttpDelete("/panel/calisanlar/pasif")]
        public async Task<IActionResult> DeleteStaff(int staffId)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            await  _staffServices.DeleteStaffAsync(businessId,staffId);
            return Ok("Çalışan pasif hale getirildi.");
        }
        [HttpPut("/panel/calisanlar/durum")]
        public async Task<IActionResult> IsActiveStaff(int staffId)
        {
            await  _staffServices.IsActiveStaffAsync(staffId);
            return Ok("Çalışanın durumu güncellendi");
        }
        [HttpPost("/panel/calisanlar/ekle")]
        public async Task<IActionResult> CreateStaff(CreateStaffDto staff)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            await _staffServices.CreateStaffAsync(businessId,staff);
            return Ok("Çalışan başarılı bir şekilde oluşturuldu.");
        }

        [HttpPut("/panel/calisanlar/guncelle")]
        public async Task<IActionResult> UpdateStaffAsync(UpdateStaffDto staff)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            await _staffServices.UpdateStaffAsync(businessId,staff);
            return Ok("Çalışan başarılı bir şekilde güncellendi");
        }
        [HttpGet("/panel/calisanlar/calisan")]
        public async Task<IActionResult> GetStaffDetail(int staffId)
        {
            var result=await _staffServices.GetStaffDetail(staffId);
            return Ok(result);
        }
        [HttpGet("/{url_adi}/hizmet/calisan")]
        [AllowAnonymous]
        public async Task<ActionResult<ListServiceStaffDto>> GetServiceStaff(string url_adi,int serviceId)
        {
            var result=await _staffServices.GetServiceStaffAsync(url_adi,serviceId);
            return Ok(result);
        }
        [HttpGet("/panel/calisanlar/calisan/bilgileri")]
        public async Task<ActionResult<GetStaffByIdDto>> GetBusinessStaffById(int staffId)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var businessStaff= await _staffServices.GetStaffById(businessId,staffId);
            return Ok(businessStaff);
        }
        [HttpGet("/panel/takvim/calisan")]
        public async Task<ActionResult<List<GetStaffCalendarDto>>> GetStaffCalender()
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var staff= await _staffServices.GetListStaffCalendarAsync(businessId);
            return Ok(staff);
            
        }
       
    }
}