using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace RandevuPlatformuUI.Controllers
{
    [Route("[controller]")]
    public class BusinessPanelController : Controller
    {
        private readonly ILogger<BusinessPanelController> _logger;

        public BusinessPanelController(ILogger<BusinessPanelController> logger)
        {
            _logger = logger;
        }
        [HttpGet("/panel")]
        public IActionResult Panel()
        {
            return View();
        }
        [HttpGet("/panel/takvim")]
        public IActionResult PanelCalendar()
        {
            return View();
        }
        [HttpGet("/panel/randevular")]
        public IActionResult PanelAppointment()
        {
            return View();
        }
        [HttpGet("/panel/calisanlar")]
        public IActionResult PanelStaff()
        {
            return View();
        }
        [HttpGet("/panel/calisanlar/{id}")]
        public IActionResult PanelStaffDetail()
        {
            return View();
        }
        [HttpGet("/panel/hizmetler")]
        public IActionResult PanelServices()
        {
            return View();
        }
        [HttpGet("/panel/musteriler")]
        public IActionResult PanelCustomer()
        {
            return View();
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