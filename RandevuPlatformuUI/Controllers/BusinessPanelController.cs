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
using RandevuPlatformuUI.Models.Appointment;
using RandevuPlatformuUI.Models.StaffViewModel;
using RandevuPlatformuUI.Models.ServiceViewModel;
using RandevuPlatformuUI.Models.CustomerViewModel;


namespace RandevuPlatformuUI.Controllers
{
    [Route("[controller]")]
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
                summary = new AppointmentSummaryViewModel(),   
                todayAppointment = new List<TodayAppointmentListViewModel>()      
            };

            var summaryResponse = await client.GetAsync("/panel?id=1");
            if (summaryResponse.IsSuccessStatusCode)
            {
                model.summary= await summaryResponse.Content.ReadFromJsonAsync<AppointmentSummaryViewModel>()?? new AppointmentSummaryViewModel();
            }

            var appointmentResponse = await client.GetAsync("panel/bugun?id=1");
            if (appointmentResponse.IsSuccessStatusCode)
            {
                model.todayAppointment= await appointmentResponse.Content.ReadFromJsonAsync<List<TodayAppointmentListViewModel>>()?? new List<TodayAppointmentListViewModel>();
            }
            return View(model);

        }
        [HttpGet("/panel/takvim")]
        public IActionResult PanelCalendar()
        {
            return View();
        }
        [HttpGet("/panel/randevular")]
        public async Task<IActionResult> PanelAppointment()
        {
            var client =_httpClientFactory.CreateClient("RandevuApi");
            var appointments=new List<BusinessAppointmentViewModel>();
            var response=await client.GetAsync("/panel/randevular?businessId=1");
            if (response.IsSuccessStatusCode)
            {
                appointments=await response.Content.ReadFromJsonAsync<List<BusinessAppointmentViewModel>>()?? new List<BusinessAppointmentViewModel>();
            }
            return View(appointments);
        }
        [HttpGet("/panel/calisanlar")]
        public async Task<IActionResult> PanelStaff()
        {
            var client =_httpClientFactory.CreateClient("RandevuApi");
            var staff=new List<ListStaffViewModel>();
            var response=await client.GetAsync("/panel/calisanlar?businessId=1");
            if (response.IsSuccessStatusCode)
            {
                staff=await response.Content.ReadFromJsonAsync<List<ListStaffViewModel>>()?? new List<ListStaffViewModel>();
            }
            return View(staff);
        }
        [HttpGet("/panel/calisanlar/{id}")]
        public IActionResult PanelStaffDetail()
        {
            return View();
        }
        [HttpGet("/panel/hizmetler")]
        public async Task<IActionResult> PanelServices()
        {
            var client= _httpClientFactory.CreateClient("RandevuApi");
            var service= new List<ListServicesViewModel>();
            var response= await client.GetAsync("/panel/hizmetler?businessId=1");
            if (response.IsSuccessStatusCode)
            {
                service= await response.Content.ReadFromJsonAsync<List<ListServicesViewModel>>()?? new List<ListServicesViewModel>();
            }
            return View(service);
        }
        [HttpGet("/panel/musteriler")]
        public async Task<IActionResult> PanelCustomer()
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var customer= new List<ListCustomerViewModel>();
            var response= await client.GetAsync("/panel/musteriler?businessId=1");
            if (response.IsSuccessStatusCode)
            {
                customer= await response.Content.ReadFromJsonAsync<List<ListCustomerViewModel>>()?? new List<ListCustomerViewModel>();
            }
            return View(customer);
        }
        [HttpGet("/panel/ayarlar")]
        public IActionResult PanelSettings()
        {
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}