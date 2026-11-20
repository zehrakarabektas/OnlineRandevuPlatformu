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
using RandevuPlatformuUI.Dto.Staff;
using RandevuPlatformuUI.Dto.StaffDto;


namespace RandevuPlatformuUI.Controllers
{
    [Route("[controller]")]
    [Authorize(Roles = "manager")]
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
        [HttpPost("/panel/takvim")]
        public async Task<IActionResult> AddAppointment(CreateAppointmentDto createAppointment)
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var response = await client.PostAsJsonAsync("/panel/randevuekle", createAppointment);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("panel/takvim");
            }
            return View();
        }
        [HttpGet("/panel/takvim/haftalik")]
        public async Task<IActionResult> WeekAppointCalendar(int filter)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            var response= await client.GetAsync($"/panel/takvim?filter={filter}");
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

        [HttpGet("/panel/randevular")]
        public async Task<IActionResult> PanelAppointment()
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var appointments = new List<BusinessAppointmentDto>();
            var response = await client.GetAsync("/panel/randevular");
            if (response.IsSuccessStatusCode)
            {
                appointments = await response.Content.ReadFromJsonAsync<List<BusinessAppointmentDto>>() ?? new List<BusinessAppointmentDto>();
            }
            return View(appointments);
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
            await client.PutAsJsonAsync("/panel/ayarlar/guncelle", updateBusinessSettings);
            return RedirectToAction("PanelSettings");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}