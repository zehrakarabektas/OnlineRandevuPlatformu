using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Logging;
using RandevuPlatformuUI.Dto.Appointment;
using RandevuPlatformuUI.Dto.Customer;
using RandevuPlatformuUI.Dto.DiscountDto;
using RandevuPlatformuUI.Dto.PaginationDto;

namespace RandevuPlatformuUI.Controllers
{
    [Route("[controller]")]
    [Authorize]
    public class CustomerPanelController : Controller
    {
        private readonly ILogger<CustomerPanelController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public CustomerPanelController(ILogger<CustomerPanelController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("/{url_adi}")]
        [AllowAnonymous]
        public async Task<IActionResult> Appointment(string url_adi)
        {
            var client =_httpClientFactory.CreateClient("RandevuApi");
            var response = await client.GetAsync($"/{Uri.EscapeDataString(url_adi)}");
            if (!response.IsSuccessStatusCode)
            {
                return View("NotFound");
            }
            var business = await response.Content.ReadFromJsonAsync<AppointmentPageDto>(); 
            var discountRes = await client.GetAsync($"/isletme/{Uri.EscapeDataString(url_adi)}/indirimler");
            ViewBag.Discounts = discountRes.IsSuccessStatusCode? await discountRes.Content.ReadFromJsonAsync<List<GetDiscountDto>>() ?? new List<GetDiscountDto>(): new List<GetDiscountDto>();
            return View(business);
        }
        [HttpGet("/{url_adi}/randevusaati")]
        [AllowAnonymous]
        public async Task<IActionResult> ChoseAppointmentHour(string url_adi, int serviceId,int? staffId,DateOnly date)
        {
            var client= _httpClientFactory.CreateClient("RandevuApi");
            var url = $"/{Uri.EscapeDataString(url_adi)}/randevuSaatleri?serviceId={serviceId}&date={date:yyyy-MM-dd}";

            if (staffId.HasValue) 
                url += $"&staffId={staffId}";

            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode);

            var slot = await response.Content.ReadFromJsonAsync<List<string>>();   
            return Json(slot);

        }
        [HttpPost("/{url_adi}/randevu/olustur")]
        [EnableRateLimiting("TokenBucket")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateAppointment(string url_adi,CreateAppointmentDto createAppointmentDto)
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var response = await client.PostAsJsonAsync($"/randevu/olustur?slug={Uri.EscapeDataString(url_adi)}", createAppointmentDto);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                return new ContentResult
                {
                    StatusCode = (int)response.StatusCode,
                    Content = string.IsNullOrWhiteSpace(body) ? "{\"message\":\"Randevu oluşturulamadı.\"}" : body,
                    ContentType = "application/json"
                };
            }
            var json= JsonDocument.Parse(body).RootElement;
            var cancelToken = json.GetProperty("cancelToken").GetString();
            return Json(new { redirect = Url.Action(nameof(ResultAppointment), new { url_adi, cancelToken }) });
        }

        [HttpGet("/{url_adi}/randevu/{cancelToken}")]
        [AllowAnonymous]
        public async Task<IActionResult> ResultAppointment(string url_adi, string cancelToken)
        {
            var client= _httpClientFactory.CreateClient("RandevuApi");
            var response=await client.GetAsync($"/{url_adi}/randevu/{cancelToken}");
            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode);
            }
            var appointmentDetail= await response.Content.ReadFromJsonAsync<CustomerAppointmentResultDto>();   
            return View(appointmentDetail);
        }
        [HttpGet("/{url_adi}/notfound")]
        [AllowAnonymous]
        public IActionResult NotFound(int url_adi)
        {
            return View();
        }
        [HttpGet("/ratelimiting")]
        [AllowAnonymous]
        public IActionResult RateLimitingPage(int url_adi)
        {
            return View();
        }
        [HttpGet("/panel/musteriler")]
        [Authorize(Roles ="1")]
        public async Task<IActionResult> PanelCustomer(int pageNumber= 1)
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var customer= new PageResultDto<BusinessCustomerDto>();
            var response= await client.GetAsync($"/panel/musteriler?pageNumber={pageNumber}");
            if (response.IsSuccessStatusCode)
            {
                customer= await response.Content.ReadFromJsonAsync<PageResultDto<BusinessCustomerDto>>()?? new PageResultDto<BusinessCustomerDto>();
            }
            return View(customer);
        }
        [HttpGet("/panel/musteriler/musteri")]
        [Authorize(Roles ="1")]
        public async Task<IActionResult> GetCustomerById(int customerId)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            var response = await client.GetAsync($"/panel/musteriler/detay?customerId={customerId}");
            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode);
            
            var customer = await response.Content.ReadFromJsonAsync<CustomerDetailDto>();
            return Json(customer);
            
        }
        [HttpPost("/panel/musteriler/musteri/noteguncelle")]
        [Authorize(Roles ="1")]
        public async Task<IActionResult> UpdateCustomerNote(UpdateCustomerNotesDto updateCustomerNotes)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            var response= await client.PutAsJsonAsync("/panel/musteri/notguncelle",updateCustomerNotes);
            if (!response.IsSuccessStatusCode)
            {
                return BadRequest("Müşteri notu kaydedilemedi!");
            }
            return Ok("Müşteri notu kaydedildi.");
            
        }
        [HttpPost("/{url_adi}/randevu/{cancelToken:guid}/iptal")]
        [AllowAnonymous]
        public async Task<IActionResult> CancelledAppointment(string url_adi,Guid cancelToken)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            var response=await client.PatchAsync($"/randevu/iptalet?slug={Uri.EscapeDataString(url_adi)}&cancelToken={cancelToken}",null);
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

    }
}