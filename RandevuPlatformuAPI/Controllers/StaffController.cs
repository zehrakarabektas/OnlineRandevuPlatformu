using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.StaffDto;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StaffController : ControllerBase
    {
        private readonly IStaffServices _staffServices;

        public StaffController(IStaffServices staffServices)
        {
            _staffServices = staffServices;
        }

        [HttpGet("/panel/calisanlar")]
        public async Task<ActionResult<List<ListStaffDto>>> BusinessStaffList(int businessId)
        {
            var result= await _staffServices.GetAllStaffAsync(businessId);
            return Ok(result);
        }
        [HttpDelete("/panel/calisanlar/pasif")]
        public async Task<IActionResult> DeleteStaff(int staffId)
        {
            await  _staffServices.DeleteStaffAsync(staffId);
            return Ok("Çalışan pasif hale getirildi.");
        }
        [HttpPost("/panel/calisanlar/ekle")]
        public async Task<IActionResult> CreateStaff(CreateStaffDto staff)
        {
            await _staffServices.CreateStaffAsync(staff);
            return Ok("Çalışan başarılı bir şekilde oluşturuldu.");
        }

        [HttpPut("/panel/calisanlar/guncelle")]
        public async Task<IActionResult> UpdateStaffAsync(UpdateStaffDto staff)
        {
            await _staffServices.UpdateStaffAsync(staff);
            return Ok("Çalışan başarılı bir şekilde güncellendi");
        }
        [HttpGet("/panel/calisanlar/{id}")]
        public async Task<IActionResult> GetStaffDetail(int id)
        {
            var result=await _staffServices.GetStaffDetail(id);
            return Ok(result);
        }
        [HttpGet("/{url_adi}/hizmet/calisan")]
        public async Task<ActionResult<ListServiceStaffDto>> GetServiceStaff(string url_adi,int serviceId)
        {
            var result=await _staffServices.GetServiceStaffAsync(url_adi,serviceId);
            return Ok(result);
        }
       
    }
}