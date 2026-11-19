using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RandevuPlatformuUI.Dto.Customer;

namespace RandevuPlatformuUI.Controllers
{
    [Route("[controller]")]
    public class CustomerPanelController : Controller
    {
        private readonly ILogger<CustomerPanelController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public CustomerPanelController(ILogger<CustomerPanelController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("/{url_adi}/")]
        public IActionResult Appointment(string url_adi)
        {
            // İşletme yoksa ya da pasifse:
            // Response.StatusCode = 404;
            // return View("BusinessNotFound");
            return View();
        }

        [HttpGet("/{url_adi}/randevu/{cancelToken}")]
        public IActionResult ResultAppointment(string url_adi, string cancelToken)
        {
            return View();
        }
        [HttpGet("/{url_adi}/notfound")]
        public IActionResult NotFound(int url_adi)
        {
            return View();
        }
        [HttpGet("/panel/musteriler")]
        public async Task<IActionResult> PanelCustomer()
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var customer= new List<ListCustomerDto>();
            var response= await client.GetAsync("/panel/musteriler");
            if (response.IsSuccessStatusCode)
            {
                customer= await response.Content.ReadFromJsonAsync<List<ListCustomerDto>>()?? new List<ListCustomerDto>();
            }
            return View(customer);
        }
        [HttpGet("/panel/musteriler/musteri")]
        public async Task<IActionResult> GetCustomerById(int customerId)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            var customer=new CustomerDetailDto();
            var response=await client.GetAsync($"/panel/musteriler/detay?customerId={customerId}");
            if (response.IsSuccessStatusCode)
            {
                customer= await response.Content.ReadFromJsonAsync<CustomerDetailDto>()?? new CustomerDetailDto();
            }
            return Json(customer);
            
        }
        [HttpPost("/panel/musteriler/musteri/noteguncelle")]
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


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}