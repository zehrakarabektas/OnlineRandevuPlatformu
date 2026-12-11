using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuApi.Dto.CustomerDto;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.CustomerDto;
using RandevuPlatformuAPI.Dto.PaginationDto;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles ="1")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("/panel/musteriler")]
        public async Task<ActionResult<PageResultDto<BusinessCustomerDto>>> GetBusinessCutsomerList(int pageNumber)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            var customers= await _customerService.GetListBusinessCustomerAsync(businessId,pageNumber);
            return Ok(customers);
        }
        [HttpGet("/panel/musteriler/detay")]
        public async Task<ActionResult<CustomerDetailDto>> GetBusinessCustomerDetail(int customerId)
        {
            var businessId= int.Parse(User.FindFirstValue("businessId")!);
            var customer= await _customerService.GetCustomerDetailAsync(businessId,customerId);
            return Ok(customer);
        }
        [HttpPut("/panel/musteri/notguncelle")]
        public async Task<IActionResult> UpdateCustomerNote(UpdateCustomerNotesDto customerNotesDto)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            await _customerService.UpdateCustomerNoteAsyc(businessId,customerNotesDto);
            return Ok("Müşteri notu başarıyla güncellendi.");
            
        }

        
        
    }
}