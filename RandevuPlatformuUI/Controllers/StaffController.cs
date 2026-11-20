using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RandevuPlatformuUI.Dto.Staff;
using RandevuPlatformuUI.Dto.TimeOffs;
using RandevuPlatformuUI.Dto.WorkingHours;
using RandevuPlatformuUI.Models.StaffViewModel;

namespace RandevuPlatformuUI.Controllers
{
    [Route("[controller]")]
    [Authorize(Roles ="manager")]
    public class StaffController : Controller
    {
        private readonly ILogger<StaffController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public StaffController(ILogger<StaffController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("/panel/calisanlar")]
        public async Task<IActionResult> PanelStaff()
        {
            var client =_httpClientFactory.CreateClient("RandevuApi");
            var staff=new List<ListStaffDto>();
            var response=await client.GetAsync("/panel/calisanlar");
            if (response.IsSuccessStatusCode)
            {
                staff=await response.Content.ReadFromJsonAsync<List<ListStaffDto>>()?? new List<ListStaffDto>();
            }
            return View(staff);
        }
        [HttpGet("/panel/calisanlar/calisan/detail")]
        public async Task<IActionResult> PanelStaffEskidetay(int staffId)
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var response=await client.GetAsync($"/panel/calisanlar/calisan?staffId={staffId}");
            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode);
            }
            var staff=await response.Content.ReadFromJsonAsync<GetStaffByIdDto>()?? new GetStaffByIdDto();
            
            return View(staff);
        }
        [HttpGet("/panel/calisanlar/calisan/detay")]
        public async Task<IActionResult> PanelStaffDetail(int staffId)
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var staffRequest=client.GetAsync($"/panel/calisanlar/calisan/bilgileri?staffId={staffId}");
            var workingHoursRequest=client.GetAsync($"/panel/calisan/calismasaatleri?staffId={staffId}");
            var timeOffsRequest=client.GetAsync($"/calisan/izinler?staffId={staffId}");

            await Task.WhenAll(staffRequest,workingHoursRequest,timeOffsRequest);
            var staffResponse=await staffRequest;
            var workingHoursResponse= await workingHoursRequest;
            var timeOffsResponse=await timeOffsRequest;

            var staffDetail= new GetStaffByIdDetailViweModel();
            if (staffResponse.IsSuccessStatusCode)
            {
                staffDetail.Staff= await staffResponse.Content.ReadFromJsonAsync<GetStaffByIdDto>() ?? new GetStaffByIdDto();
            }
            if (workingHoursResponse.IsSuccessStatusCode)
            {
                staffDetail.WorkingHours= await workingHoursResponse.Content.ReadFromJsonAsync<List<GetWorkingHoursDto>>() ?? new List<GetWorkingHoursDto>();
            }
            if (timeOffsResponse.IsSuccessStatusCode)
            {
                staffDetail.TimeOffs= await timeOffsResponse.Content.ReadFromJsonAsync<List<GetTimeOffsDto>>() ?? new List<GetTimeOffsDto>();
            }
            
            return View(staffDetail);
            
        }
        [HttpPost("/panel/calisanlar/durum")]
        public async Task<IActionResult> StaffStatus(int staffId)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            var response=await client.PutAsync($"/panel/calisanlar/durum?staffId={staffId}",null);
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"]="Çalışan durumu değiştirilemedi!";
            }
            return RedirectToAction("PanelStaff");
        }
        [HttpPost("/panel/calisanlar/calisanekle")]
        public async Task<IActionResult> CreateStaff(CreateStaffDto createStaff)
        {
            var client =_httpClientFactory.CreateClient("RandevuApi");
            var response=await client.PostAsJsonAsync("/panel/calisanlar/ekle",createStaff);
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"]="Çalışan eklenemedi!";
            }
            return RedirectToAction("PanelStaff");
        }
        [HttpGet("/panel/calisanlar/calisan")]
        public async Task<IActionResult> GetStaffById(int staffId)
        {
            var client = _httpClientFactory.CreateClient("RandevuApi");
            var response=await client.GetAsync($"/panel/calisanlar/calisan/bilgileri?staffId={staffId}");
            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode);
            }
            var staff=await response.Content.ReadFromJsonAsync<GetStaffByIdDto>()?? new GetStaffByIdDto();
            
            return Json(staff);
        }
        [HttpPost("/panel/calisanlar/calisan/guncelle")]
        public async Task<IActionResult> UpdateStaff(UpdateStaffDto updateStaff)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            await client.PutAsJsonAsync("/panel/calisanlar/guncelle",updateStaff);
            return RedirectToAction("PanelStaff");
        }
        [HttpPost("/panel/calisanlar/calisan/detay/calismasaatleri/düzenle")]
        public async Task<IActionResult> UpdateWorkingHours(int staffId,[Bind(Prefix = "WorkingHoursDtos")] List<UpdateWorkingHoursDto> updateWorkingHours)
        {
            var client= _httpClientFactory.CreateClient("RandevuApi");
            await client.PutAsJsonAsync("/panel/calisan/calismasaatleri/guncelle",updateWorkingHours);
            return Redirect($"/panel/calisanlar/calisan/detay?staffId={staffId}");
        }
        [HttpPost("/panel/calisanlar/calisan/izin")]
        public async Task<IActionResult> AddTimeOffs(UpdateTimeOffsDto timeOffs)
        {
            var client=_httpClientFactory.CreateClient("RandevuApi");
            var response=await client.PostAsJsonAsync("/calisan/izinekle",timeOffs);
            var body = await response.Content.ReadAsStringAsync();
            return new ContentResult
            {
                Content = body,
                ContentType = "application/json",
                StatusCode = (int)response.StatusCode
            };
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}