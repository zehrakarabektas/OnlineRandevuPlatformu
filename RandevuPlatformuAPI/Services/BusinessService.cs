using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.BusinessDto;
using RandevuPlatformuAPI.Dto.ServicesDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class BusinessService : IBusinessService
    {
        private readonly ApiContext _context;

        public BusinessService(ApiContext context)
        {
            _context = context;
        }

        public async Task<BusinessSettingsDto> GetBusinessAsync(int id)
        {
            var business= await _context.Businesses.FindAsync(id);
            if(business!=null)
            {
                return new BusinessSettingsDto
                {
                    Id=business.Id,
                    Name=business.Name,
                    Phone=business.Phone,
                    Eposta=business.Email,
                    Adress=business.Address,
                    Slug=business.Slug,
                    TimeZone=business.TimeZone,
                    SlotMinutes=business.SlotMinutes,
                    CancelLimitHours=business.CancelLimitHours
                    
                };
            }
            throw new NotImplementedException("İşletme bulunamadı.");
        }

        public async Task<bool> IsBusinessAsync(string slug)
        {
            var result= await _context.Businesses.AnyAsync(x=>x.Slug==slug);
            return result;
        }

        public async Task UpdateBusinessAsync(int businessId,UpdateBusinessSettingsDto updatebusiness)
        {
            var business=await _context.Businesses.FindAsync(businessId);
            if (business == null || businessId!=updatebusiness.Id)
            { 
                throw new NotImplementedException("Güncellenecek işletme bulunamadı.");
            }
            _context.Entry(business).CurrentValues.SetValues(updatebusiness);
            await _context.SaveChangesAsync();

        }

        public async Task<AppointmentPageDto> BusinessAppointmentPage(string url_adi)
        {
            var business= await  _context.Businesses
                .Include(x=>x.Services)
                .FirstOrDefaultAsync(x=>x.Slug==url_adi);
            if(business!=null&& business.IsActive!=false)
            {
                return new AppointmentPageDto
                {
                    BusinessName=business.Name,
                    Adress=business.Address,
                    Phone=business.Phone,
                    Services= business.Services.Select(x=> new ListServicesDto
                    {
                        Id=x.Id,
                        Name=x.Name,
                        DurationMinutes=x.DurationMinutes,
                        Price=x.Price
                    }).ToList()
                    
                };
            }
            
            throw new NotImplementedException("İşletme sayfası bulunamadı");
        }
    }
}