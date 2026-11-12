using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.CustomerDto;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("/panel/musteriler")]
        public async Task<ActionResult<List<BusinessCustomerDto>>> GetBusinessCutsomerList(int businessId)
        {
            var customers= await _customerService.GetListBusinessCustomerAsync(businessId);
            return Ok(customers);
        }
        [HttpGet("/panel/musteriler/detay")]
        public async Task<IActionResult> GetBusinessCustomerDetail(int id)
        {
            var customer= await _customerService.GetCustomerDetailAsync(id);
            return Ok(customer);
        }
        
    }
}