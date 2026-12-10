using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.DiscountDto;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles ="1")]
    public class DiscountController : ControllerBase
    {
        private readonly IDiscountService _discountService;

        public DiscountController(IDiscountService discountService)
        {
            _discountService = discountService;
        }

        [HttpPost("/panel/indirim/kaydet")]
        public async Task<IActionResult> CreateDiscount(CreateDiscountDto dto)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            await _discountService.CreateDiscountAsync(businessId, dto);
            return Ok();
        }
        [HttpPatch("/panel/indirim/pasif")]
        public async Task<IActionResult> DeleteDiscount([FromQuery] int? serviceId)
        {
            var businessId=int.Parse(User.FindFirstValue("businessId")!);
            await _discountService.DeleteDiscountAsync(businessId, serviceId);
            return Ok();
        }
        [HttpGet("/panel/indirimler")]
        public async Task<ActionResult<List<GetDiscountDto>>> GetDiscountAsync()
        {
            var businessId = int.Parse(User.FindFirstValue("businessId")!);
            var discounts = await _discountService.GetActiveDiscountsAsync(businessId);
            return Ok(discounts);
        }
        [HttpGet("/isletme/{slug}/indirimler")]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetDiscountDto>>> GetPublicDiscounts(string slug)
        {
            return Ok(await _discountService.GetActiveDiscountsBySlugAsync(slug));
        }
    }
}