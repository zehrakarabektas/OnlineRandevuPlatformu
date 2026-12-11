using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.DiscountDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;
using RandevuPlatformuAPI.Templates;

namespace RandevuPlatformuAPI.Services
{
    public class DiscountService : IDiscountService
    {
        private readonly ApiContext _context;

        public DiscountService(ApiContext context)
        {
            _context = context;
        }
        public async Task CreateDiscountAsync(int businessId, CreateDiscountDto createDiscountDto)
        {
            if (createDiscountDto.ServiceId != null)
            {
                var service = await _context.Services.AnyAsync(x => x.Id == createDiscountDto.ServiceId && x.BusinessId == businessId);
                if (!service)
                    throw new KeyNotFoundException("Hizmet bulunamadı.");
            }
            var discount=await _context.Discounts.FirstOrDefaultAsync(d => d.BusinessId == businessId && d.ServiceId == createDiscountDto.ServiceId);

            if (discount == null)
            {
                discount = new Discount { BusinessId = businessId, ServiceId = createDiscountDto.ServiceId };
                _context.Discounts.Add(discount);
            }
            
            discount.Percent=createDiscountDto.Percent;
            discount.Description=createDiscountDto.Description;
            discount.Type=createDiscountDto.Type;
            discount.IsActive = true;
            if (createDiscountDto.EndAt.HasValue)
            {
                var timeZone = await _context.Businesses
                    .Where(b => b.Id == businessId)
                    .Select(b => b.TimeZone)
                    .FirstAsync();
            
                discount.EndAt = createDiscountDto.EndAt.Value.ToUtc(timeZone);
            
                if (discount.EndAt <= DateTime.UtcNow)
                    throw new InvalidOperationException("Bitiş zamanı geçmişte olamaz.");
            }
            else
                discount.EndAt = null;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteDiscountAsync(int businessId, int? serviceId)
        {
            var discount = await _context.Discounts.Where(x=>x.BusinessId==businessId&& x.ServiceId==serviceId).FirstOrDefaultAsync();
            if (discount == null)
            {
                throw new KeyNotFoundException("İndirim bulunamadı!");
            }
            discount.IsActive=false;
            await _context.SaveChangesAsync();
    
        }

        public async Task<List<GetDiscountDto>> GetActiveDiscountsAsync(int businessId)
        {
            var business= await _context.Businesses.Where(x=>x.IsActive && x.Id==businessId).FirstOrDefaultAsync()?? throw new KeyNotFoundException("İşletme bulunamadı!");

            return await _context.Discounts.Where(x=>x.BusinessId==businessId && x.IsActive && (x.EndAt == null || x.EndAt > DateTime.UtcNow)&& x.Type == DiscountType.everyone)
                .Select(d => new GetDiscountDto
                {
                    Id = d.Id,
                    ServiceId = d.ServiceId,
                    Percent = d.Percent,
                    Description = d.Description,
                    EndAt = d.EndAt == null ? null : d.EndAt.Value.ToLocal(business.TimeZone),
                    Type = d.Type
                })
                .ToListAsync();
        }
        public int CalculatePercent(List<GetDiscountDto> activeDiscounts, int serviceId)
        {
            var special = activeDiscounts.FirstOrDefault(d => d.ServiceId == serviceId);
            if (special != null)
                return special.Percent;
        
            var general = activeDiscounts.FirstOrDefault(d => d.ServiceId == null);
            return general?.Percent ?? 0;
        }
        public async Task<List<GetDiscountDto>> GetActiveDiscountsBySlugAsync(string slug)
        {
            var businessId = await _context.Businesses
                .Where(b => b.Slug == slug && b.IsActive)
                .Select(b => (int?)b.Id)
                .FirstOrDefaultAsync()
                ?? throw new KeyNotFoundException("İşletme bulunamadı.");
        
            return await GetActiveDiscountsAsync(businessId);
        }
    }
}