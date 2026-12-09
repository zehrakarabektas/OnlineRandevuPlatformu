using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.DiscountDto;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IDiscountService
    {
        Task<List<GetDiscountDto>> GetActiveDiscountsAsync(int businessId);
        Task CreateDiscountAsync(int businessId,CreateDiscountDto createDiscountDto);
        Task DeleteDiscountAsync(int businessId,int? serviceId);
        int CalculatePercent(List<GetDiscountDto> activeDiscounts, int serviceId);
        Task<List<GetDiscountDto>> GetActiveDiscountsBySlugAsync(string slug);
    
    }
}