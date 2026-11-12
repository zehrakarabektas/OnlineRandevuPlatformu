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
    public class StaffPanelController : Controller
    {
        private readonly ILogger<StaffPanelController> _logger;

        public StaffPanelController(ILogger<StaffPanelController> logger)
        {
            _logger = logger;
        }
        [HttpGet("/takvimim")]
        public IActionResult MyCalendar()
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