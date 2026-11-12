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
    public class CustomerPanelController : Controller
    {
        private readonly ILogger<CustomerPanelController> _logger;

        public CustomerPanelController(ILogger<CustomerPanelController> logger)
        {
            _logger = logger;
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


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}