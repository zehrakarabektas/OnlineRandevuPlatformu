using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.ServicesDto;
using RandevuPlatformuAPI.Dto.StaffDto;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceServices _serviceServices;

        public ServiceController(IServiceServices serviceServices)
        {
            _serviceServices = serviceServices;
        }
        [HttpGet("/panel/hizmetler")]
        public async Task<ActionResult<List<ListServicesDto>>> BusinessServiceList(int businessId)
        {
            var businessService= await _serviceServices.GetAllServiceAsync(businessId);
            return Ok(businessService);
        }

        [HttpPut("/panel/hizmetler/guncelle")]
        public async Task<IActionResult> UpdateBusinessService(UpdateServiceDto service)
        {
            await _serviceServices.UpdateServiceAsync(service);
            return Ok("Hizmet başarılı bir şekilde güncellendi.");
        }
        [HttpPost("/panel/hizmetler/ekle")]
        public async Task<IActionResult> CreateBusinessService(CreateServiceDto service)
        {
            await _serviceServices.CreateServiceAsync(service);
            return Ok("Hizmet başarılı bir şekilde eklendi.");
        }
        [HttpDelete("/panel/hizmetler/pasif")]
        public async Task<IActionResult> DeleteBusinessService(int serviceId)
        {
            await _serviceServices.DeleteServiceAsync(serviceId);
            return Ok("Hizmet başarılı bir şekilde pasif hale getirildi.");
        }



    }
}