using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RandevuPlatformuUI.Dto.Appointment;
using RandevuPlatformuUI.Dto.Business;
using RandevuPlatformuUI.Dto.StaffDto;
using RandevuPlatformuUI.Models.StaffPanel;
using RandevuPlatformuUI.Models.StaffViewModel;
using static RandevuPlatformuUI.Dto.Appointment.AppointmentBaseDto;

namespace RandevuPlatformuUI.Controllers
{
    [Route("[controller]")]
    public class StaffPanelController : Controller
    {
        private readonly ILogger<StaffPanelController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public StaffPanelController(ILogger<StaffPanelController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("/takvimim")]
        public async Task<IActionResult> MyCalendar()
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var panel= new MyCalendarViewModel();
            var staffRequest= client.GetAsync("/myDetail");
            var appointmentRequest = client.GetAsync($"/takvimim");
            
            await Task.WhenAll(staffRequest,appointmentRequest);
            var staffResponse= await staffRequest;
            var appointmentResponse= await appointmentRequest;

            
            if (staffResponse.IsSuccessStatusCode )
            {
                panel.Staff = await staffResponse.Content.ReadFromJsonAsync<GetStaffCalendarDto>() ?? new GetStaffCalendarDto();
               
            }
            else
            {
                 _logger.LogWarning("Ayarlar alınamadı: {Status}", staffResponse.StatusCode);
                return View("Error");
            }
            
            if (appointmentResponse.IsSuccessStatusCode)
            {
                panel.Appointment = await appointmentResponse.Content.ReadFromJsonAsync<List<StaffAppointmentDto>>() ?? new List<StaffAppointmentDto>();
            }
            return View(panel);
        }
        [HttpGet("/takvimim/haftalik")]
        public async Task<IActionResult> WeekAppointCalendar(DateTime? date,int? filter)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            var response= await client.GetAsync($"/takvimim?filter={filter}"+ (date.HasValue ? "&date=" + date.Value.ToString("yyyy-MM-dd") : ""));
            var weekcalendar= new List<StaffAppointmentDto>();
            if (response.IsSuccessStatusCode)
            {
                weekcalendar= await response.Content.ReadFromJsonAsync<List<StaffAppointmentDto>>();
            }
            return Json(weekcalendar);
            
        }
        [HttpGet("/takvimim/randevu/detay")]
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
        [HttpPatch("/takvimim/randevu/guncelle")]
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
        [HttpDelete("/izin/sil")]
        public async Task<IActionResult> DeleteTimeOff(int timeOffsId)
        {
            var client =_httpClientFactory.CreateClient("RandevuApi");
            var response=await client.DeleteAsync($"/calisan/izin/sil?timeOffsId={timeOffsId}");
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                return new ContentResult
                {
                    StatusCode = (int)response.StatusCode,
                    Content = string.IsNullOrWhiteSpace(body) ? "İzin silinemedi." : body,
                    ContentType = "text/plain; charset=utf-8"
                };
            }
            return Ok("İzin başarılı bir şekilde silindi.");
        }
        
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}