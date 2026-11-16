using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.ServicesDto;
using RandevuPlatformuAPI.Dto.StaffDto;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles ="manager")]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceServices _serviceServices;

        public ServiceController(IServiceServices serviceServices)
        {
            _serviceServices = serviceServices;
        }
        [HttpGet("/panel/hizmetler")]
        public async Task<ActionResult<List<ListServicesDto>>> BusinessServiceList()
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            var businessService= await _serviceServices.GetAllServiceAsync(businessId);
            return Ok(businessService);
        }
        [HttpGet("/panel/hizmetler/hizmet")]
        [AllowAnonymous]
        public async Task<ActionResult<GetServiceByIdDto>> GetBusinessServiceById(int serviceId)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            var businessService= await _serviceServices.GetServiceByIdAsync(serviceId,businessId);
            return Ok(businessService);
        }

        [HttpPut("/panel/hizmetler/guncelle")]
        public async Task<IActionResult> UpdateBusinessService(UpdateServiceDto service)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            await _serviceServices.UpdateServiceAsync(businessId,service);
            return Ok("Hizmet başarılı bir şekilde güncellendi.");
        }
        [HttpPost("/panel/hizmetler/ekle")]
        public async Task<IActionResult> CreateBusinessService(CreateServiceDto service)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            await _serviceServices.CreateServiceAsync(businessId,service);
            return Ok("Hizmet başarılı bir şekilde eklendi.");
        }
        [HttpPut("/panel/hizmetler/durum")]
        public async Task<IActionResult> IsActiveBusinessService(int serviceId)
        {
            //businesıd ile service içindeki id uyusuyormu kontrol eklencek
            await _serviceServices.IsActiveServiceAsync(serviceId);
            return Ok("Hizmet durumu güncellendi.");
        }



    }
}