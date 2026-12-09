using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RandevuPlatformuUI.Models;
using Microsoft.AspNetCore.Authorization;
using RandevuPlatformuUI.Dto.Appointment;
using static RandevuPlatformuUI.Dto.Appointment.AppointmentBaseDto;
using RandevuPlatformuUI.Dto.Business;
using RandevuPlatformuUI.Models.BusinessPanel;
using RandevuPlatformuUI.Dto.StaffDto;
using RandevuPlatformuUI.Models.Appointment;
using RandevuPlatformuUI.Dto.PaginationDto;
using System.Security.Claims;
using RandevuPlatformuUI.Dto.DiscountDto;
using RandevuPlatformuUI.Dto.Service;


namespace RandevuPlatformuUI.Controllers
{
    [Route("[controller]")]
    [Authorize(Roles = "1")]
    public class BusinessPanelController : Controller
    {
        private readonly ILogger<BusinessPanelController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public BusinessPanelController(ILogger<BusinessPanelController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("/panel")]
        public async Task<IActionResult> Panel()
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");

            var model = new BusinessPanelViewModel
            {
                summary = new AppointmentSummaryDto(),
                todayAppointment = new List<TodayAppointmentListDto>()
            };

            var summaryResponse = await client.GetAsync("/panel");
            if (summaryResponse.IsSuccessStatusCode)
            {
                model.summary = await summaryResponse.Content.ReadFromJsonAsync<AppointmentSummaryDto>() ?? new AppointmentSummaryDto();
            }

            var appointmentResponse = await client.GetAsync("panel/bugun");
            if (appointmentResponse.IsSuccessStatusCode)
            {
                model.todayAppointment = await appointmentResponse.Content.ReadFromJsonAsync<List<TodayAppointmentListDto>>() ?? new List<TodayAppointmentListDto>();
            }
            return View(model);

        }

        [HttpGet("/panel/takvim")]
        public async Task<IActionResult> PanelCalendar()
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var panel = new BusinessCalendarViewModel();

            var businessRequest = client.GetAsync("/panel/ayarlar");
            var staffRequest = client.GetAsync("/panel/takvim/calisan");
            var appointmentRequest = client.GetAsync($"/panel/takvim");

            await Task.WhenAll(businessRequest, staffRequest, appointmentRequest);

            var businessResponse = await businessRequest;
            var staffResponse = await staffRequest;
            var appointmentResponse = await appointmentRequest;
    
            if (businessResponse.IsSuccessStatusCode)
            {
                panel.Business = await businessResponse.Content.ReadFromJsonAsync<BusinessSettingsDto>() ?? new BusinessSettingsDto();
            }
            else
            {
                 _logger.LogWarning("Ayarlar alınamadı: {Status}", businessResponse.StatusCode);
                return View("Error");
            }
            if (staffResponse.IsSuccessStatusCode )
            {
                panel.Staff = await staffResponse.Content.ReadFromJsonAsync<List<GetStaffCalendarDto>>() ?? new List<GetStaffCalendarDto>();
               
            }
            
            if (appointmentResponse.IsSuccessStatusCode)
            {
                panel.Appointment = await appointmentResponse.Content.ReadFromJsonAsync<List<BusinessAppointmentDto>>() ?? new List<BusinessAppointmentDto>();
            }
            return View(panel);
        }

        [HttpPost("/randevu/ekle")]
        public async Task<IActionResult> AddAppointment(CreateAppointmentDto createAppointment)
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var response = await client.PostAsJsonAsync("/randevu/ekle", createAppointment);
            return new ContentResult
            {
                StatusCode = (int)response.StatusCode,
                Content = await response.Content.ReadAsStringAsync(),
                ContentType = "application/json"
            };
        }
        [HttpGet("/panel/takvim/haftalik")]
        public async Task<IActionResult> WeekAppointCalendar(int filter,DateTime? date)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            var response= await client.GetAsync($"/panel/takvim?filter={filter}"+ (date.HasValue ? "&date=" + date.Value.ToString("yyyy-MM-dd") : ""));
            var weekcalendar= new List<BusinessAppointmentDto>();
            if (response.IsSuccessStatusCode)
            {
                weekcalendar= await response.Content.ReadFromJsonAsync<List<BusinessAppointmentDto>>();
            }
            return Json(weekcalendar);
            
        }
        [HttpGet("/panel/takvim/randevu/detay")]
        public async Task<IActionResult> GetAppointmentDetailCalendar(int appointmentId)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            var response= await client.GetAsync($"/randevu-detail?appointId={appointmentId}");
            var appointmentDetail= new AppointmentDetailDto();
            if (response.IsSuccessStatusCode)
            {
                appointmentDetail= await response.Content.ReadFromJsonAsync<AppointmentDetailDto>();
            }
            return Json(appointmentDetail);
            
        }
        [HttpPatch("/panel/randevu/guncelle")]
        public async Task<IActionResult> UpdateAppointmentStatus(int appointmentId, int status)
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var response = await client.PatchAsync($"/randevu/guncelle?appointmentId={appointmentId}&status={status}", null);
        
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                return new ContentResult
                {
                    StatusCode = (int)response.StatusCode,
                    Content = string.IsNullOrWhiteSpace(body) ? "Randevu durumu güncellenemedi." : body,
                    ContentType = "text/plain; charset=utf-8"
                };
            }
            return Ok("Randevu durumu güncellendi.");
        }
        [HttpPatch("/panel/randevu/iptal")]
        public async Task<IActionResult> CancelledAppointmentStatus(int appointmentId)
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var response = await client.PatchAsync($"/randevu/iptal?appointmentId={appointmentId}", null);
        
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                return new ContentResult
                {
                    StatusCode = (int)response.StatusCode,
                    Content = string.IsNullOrWhiteSpace(body) ? "Randevu iptal edilemedi." : body,
                    ContentType = "text/plain; charset=utf-8"
                };
            }
            return Ok("Randevu iptal edildi.");
        }

        [HttpGet("/panel/randevular")]
        public async Task<IActionResult> PanelAppointment(DateTime? from, DateTime? to, int? staffId, int? serviceId, int? status,int? pageNumber)
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var panel = new BusinessAppointmentViewModel();
            var staffRequest = client.GetAsync("/panel/takvim/calisan");
            var appointmentRequest = client.GetAsync($"/panel/randevular?datestart={from:yyyy-MM-dd}&dateend={to:yyyy-MM-dd}&staffId={staffId}&serviceId={serviceId}&status={status}&pageNumber={pageNumber ?? 1}");

            await Task.WhenAll(staffRequest, appointmentRequest);

            var staffResponse = await staffRequest;
            var appointmentResponse = await appointmentRequest;
    
            if (staffResponse.IsSuccessStatusCode )
            {
                panel.Staff = await staffResponse.Content.ReadFromJsonAsync<List<GetStaffCalendarDto>>() ?? new List<GetStaffCalendarDto>();
               
            }
            
            if (appointmentResponse.IsSuccessStatusCode)
            {
                panel.Appointment = await appointmentResponse.Content.ReadFromJsonAsync<PageResultDto<BusinessAppointmentDto>>() ?? new PageResultDto<BusinessAppointmentDto>();
            }
            return View(panel);
        }

        [HttpGet("/panel/ayarlar")]
        public async Task<IActionResult> PanelSettings()
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var settings = new BusinessSettingsDto();
            var response = await client.GetAsync("/panel/ayarlar");
            if (response.IsSuccessStatusCode)
            {
                settings = await response.Content.ReadFromJsonAsync<BusinessSettingsDto>() ?? new BusinessSettingsDto();
            }
            return View(settings);
        }
        [HttpPost("/panel/ayarlar/guncelle")]
        public async Task<IActionResult> UpdatePanelSettings(UpdateBusinessSettingsDto updateBusinessSettings)
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var response=await client.PutAsJsonAsync("/panel/ayarlar/guncelle", updateBusinessSettings);
            if(response.IsSuccessStatusCode)
                return Ok();
            var body = await response.Content.ReadAsStringAsync();
            return new ContentResult
            {
                Content = body,
                ContentType = "application/json",
                StatusCode = (int)response.StatusCode
            };
        }
        [HttpGet("/panel/kampanyalar")]
        public async Task<IActionResult> PanelDiscount()
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
        
            var discountsRes = await client.GetAsync("/panel/indirimler");
            var servicesRes = await client.GetAsync("/panel/hizmetler");
        
            if (!discountsRes.IsSuccessStatusCode || !servicesRes.IsSuccessStatusCode)
                return View("Error");
        
            var model = new BusinessDiscountsViewModel
            {
                Discounts = await discountsRes.Content.ReadFromJsonAsync<List<GetDiscountDto>>() ?? new(),
                Services=await servicesRes.Content.ReadFromJsonAsync<List<ListServicesDto>>()??new()
            };
        
            return View(model);
        }
        [HttpPost("/panel/kampanyalar/pasif")]
        public async Task<IActionResult> DeleteDiscount([FromQuery] int? serviceId)
        {
            var client= _httpClientFactory.CreateClient("RandevuApi");
            var response=await client.PatchAsync($"/panel/indirim/pasif?serviceId={serviceId}", null);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                return new ContentResult
                {
                    StatusCode = (int)response.StatusCode,
                    Content = string.IsNullOrWhiteSpace(body) ? "Kampanya durumu güncellenemedi." : body,
                    ContentType = "text/plain; charset=utf-8"
                };
            }
            return Ok("Kampanya durumu güncellendi.");
            
        }
        [HttpPost("/panel/kampanyalar/kaydet")]
        public async Task<IActionResult> CreateDiscount(CreateDiscountDto createDiscountDto)
        {
            var client =_httpClientFactory.CreateClient("RandevuApi");
            var response=await client.PostAsJsonAsync("/panel/indirim/kaydet",createDiscountDto);
            if (response.IsSuccessStatusCode)
                return Ok();

            return new ContentResult
            {
                StatusCode = (int)response.StatusCode,
                Content = await response.Content.ReadAsStringAsync(),
                ContentType = "application/json; charset=utf-8"
            };
        }
        
    }
}