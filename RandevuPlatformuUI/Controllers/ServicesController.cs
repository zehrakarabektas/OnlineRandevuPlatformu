using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RandevuPlatformuUI.Dto.Service;
using RandevuPlatformuUI.Dto.Staff;

namespace RandevuPlatformuUI.Controllers
{
    [Route("[controller]")]
    public class ServicesController : Controller
    {
        private readonly ILogger<ServicesController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public ServicesController(ILogger<ServicesController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index()
        {
            return View();
        }
        
        [HttpGet("/panel/hizmetler")]
        [Authorize(Roles ="1")]
        public async Task<IActionResult> PanelServices()
        {
            var client= _httpClientFactory.CreateClient("RandevuApi");
            var service= new List<ListServicesDto>();
            var staff=new List<ListStaffDto>();
            
            var serviceRequest= client.GetAsync("/panel/hizmetler");
            var staffRequest= client.GetAsync("/panel/calisanlar");
            await Task.WhenAll(serviceRequest,staffRequest);
            var serviceResponse= await serviceRequest;
            var staffResponse=await staffRequest;
            if (serviceResponse.IsSuccessStatusCode)
            {
                service= await serviceResponse.Content.ReadFromJsonAsync<List<ListServicesDto>>()?? new List<ListServicesDto>(); 
            }
            if (staffResponse.IsSuccessStatusCode)
            {
                staff= await staffResponse.Content.ReadFromJsonAsync<List<ListStaffDto>>()?? new List<ListStaffDto>(); 
            }

            ViewData["StaffList"] = staff;
            return View(service);
        }
        [HttpPost("/panel/hizmetler/ekle")]
        public async Task<IActionResult> CreateService(CreateServiceDto createService)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            var response=await client.PostAsJsonAsync("/panel/hizmetler/ekle",createService);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("PanelServices");
            }
            // fetch ile yapılıp modal kapanmadan yapılmaya calıscam
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine("API HATASI: " + error);
            TempData["Error"] = "Hizmet kaydedilemedi, lütfen tekrar deneyin.";
            return RedirectToAction("PanelServices");
        }
        [HttpPost("/panel/hizmetler/durum")]
        public async Task<IActionResult> ServiceStatus(int serviceId)
        {
            var client= _httpClientFactory.CreateClient("RandevuApi");
            var response=await client.PutAsync($"/panel/hizmetler/durum?serviceId={serviceId}",null);
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"]="Hizmet durumu değiştirilemedi!";
            }
            return RedirectToAction("PanelServices");
            
        }
        [HttpGet("/panel/hizmetler/hizmet/detail")]
        public async Task<IActionResult> GetServiceById(int serviceId)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            var response= await client.GetAsync($"/panel/hizmetler/hizmet?serviceId={serviceId}");
            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode);
                
            }
            var service=await response.Content.ReadFromJsonAsync<GetServiceByIdDto>()??new GetServiceByIdDto();
            return Json(service);
        }
        [HttpPost("/panel/hizmetler/hizmet")]
        public async Task<IActionResult> UpdateService(UpdateServiceDto updateServiceDto)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            await client.PutAsJsonAsync("/panel/hizmetler/guncelle",updateServiceDto);

            return RedirectToAction("PanelServices");
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}