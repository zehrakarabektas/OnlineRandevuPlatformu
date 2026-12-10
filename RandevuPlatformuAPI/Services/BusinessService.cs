using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.BusinessDto;
using RandevuPlatformuAPI.Dto.ServicesDto;
using RandevuPlatformuAPI.Dto.StaffDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;
using RandevuPlatformuAPI.Templates;

namespace RandevuPlatformuAPI.Services
{
    public class BusinessService : IBusinessService
    {
        private readonly ApiContext _context;
        private readonly ITimeOffsService timeOffsService;
        private readonly IDiscountService discountService;

        public BusinessService(ApiContext context, ITimeOffsService timeOffsService, IDiscountService discountService)
        {
            _context = context;
            this.timeOffsService = timeOffsService;
            this.discountService = discountService;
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
                    CancelLimitHours=business.CancelLimitHours,
                    RewardEnabled = business.RewardEnabled,
                    RewardEveryNthAppointment = business.RewardEveryNthAppointment,
                    RewardDiscountRate = business.RewardDiscountRate,
                    
                };
            }
            throw new KeyNotFoundException("İşletme bulunamadı.");
        }

        public async Task<bool> IsBusinessAsync(string slug)
        {
            var result= await _context.Businesses.AnyAsync(x=>x.Slug==slug);
            return result;
        }
        public async Task<int> GetBusinessIdAsync(string slug)
        {
            var result=await _context.Businesses.Where(x=>x.Slug==slug && x.IsActive).Select(x=>x.Id).FirstOrDefaultAsync();
            if (result != 0)
            {
                return result;
            }
            throw new KeyNotFoundException("İşletme bulunamadı.");
        }

        public async Task UpdateBusinessAsync(int businessId,UpdateBusinessSettingsDto updatebusiness)
        {
            var business=await _context.Businesses.FindAsync(businessId);
            if (business == null || businessId!=updatebusiness.Id)
            { 
                throw new KeyNotFoundException("Güncellenecek işletme bulunamadı.");
            }
            if (!string.IsNullOrWhiteSpace(updatebusiness.Slug) && updatebusiness.Slug != business.Slug)
            {
                var isSlug = await _context.Businesses
                    .AnyAsync(b => b.Slug == updatebusiness.Slug && b.Id != businessId);
                if (isSlug)
                    throw new InvalidOperationException("Bu URL adı başka bir işletme tarafından kullanılıyor.");
        
                business.Slug = updatebusiness.Slug;
            }
            business.Name= updatebusiness.Name ?? business.Name;
            business.Phone= Phone.Normalize(updatebusiness.Phone) ?? business.Phone;
            business.Email= updatebusiness.Eposta ?? business.Email;
            business.Address= updatebusiness.Adress ?? business.Address;
            business.TimeZone= updatebusiness.TimeZone ?? business.TimeZone;
            business.SlotMinutes= updatebusiness.SlotMinutes;
            business.CancelLimitHours= updatebusiness.CancelLimitHours ?? business.CancelLimitHours;
            business.RewardEnabled= updatebusiness.RewardEnabled;
            business.RewardEveryNthAppointment= updatebusiness.RewardEveryNthAppointment;
            business.RewardDiscountRate= updatebusiness.RewardDiscountRate;
            await _context.SaveChangesAsync();

        }

        public async Task<AppointmentPageDto> BusinessAppointmentPage(string url_adi)
        {
            var from=DateTime.UtcNow.Date.AddDays(-1);
            var to=from.AddDays(32);
            var business= await  _context.Businesses
                .Include(x=>x.Services).Include(x=>x.Staff).ThenInclude(x=>x.StaffServices)
                .Include(x=>x.Staff).ThenInclude(x=>x.WorkingHours)
                .Include(x=>x.Staff).ThenInclude(x=>x.TimeOffs.Where(t=>t.EndAt>=from&&t.StartAt<=to))
                .FirstOrDefaultAsync(x=>x.Slug==url_adi);
            if(business!=null&& business.IsActive!=false)
            {
                return new AppointmentPageDto
                {
                    BusinessName=business.Name,
                    Adress=business.Address,
                    Phone=business.Phone,
                    Services= business.Services.Where(x=>x.IsActive).Select(x=> new ListServicesDto
                    {
                        Id=x.Id,
                        Name=x.Name,
                        DurationMinutes=x.DurationMinutes,
                        Price=x.Price,
                        Description=x.Description,
                    }).ToList(),
                    Staff=business.Staff.Where(x=>x.IsActive).Select(x=> new StaffSharedDto
                    {
                        Id= x.Id,
                        FullName= x.FullName,
                        Title=x.Title,
                        Color=x.Color,
                        ServiceIds = x.StaffServices.Select(ss => ss.ServiceId).ToList(),
                        Service=x.StaffServices.Select(ss => new StaffServiceDto
                        {
                            ServiceId=ss.ServiceId,
                            Price=ss.Price?? ss.Services.Price
                        }).ToList(),
                        WorkingDays = x.WorkingHours.Select(w => (int)w.DayOfWeek).Distinct().ToList(),
                        TimeOffDays = timeOffsService.GetOffDates(x.TimeOffs, DateTime.UtcNow.ToLocal(business.TimeZone).Date, business.TimeZone)
                    }).ToList(),
                    
                };
            }
            
            throw new KeyNotFoundException("İşletme sayfası bulunamadı");
        }
        public async Task<List<string>> BusinessAppointmentHour(string url_adi,int serviceId,int? staffId,DateOnly date)
        {
            var timeSlot= new List<string>();

            var business= await  _context.Businesses.FirstOrDefaultAsync(x=>x.Slug==url_adi&& x.IsActive)?? throw new KeyNotFoundException("İşletme sayfası bulunamadı");

            var service=await _context.Services.FirstOrDefaultAsync(x=>x.Id==serviceId && x.BusinessId==business.Id && x.IsActive) ?? throw new KeyNotFoundException("İşletmeye ait hizmet bulunamadı.");

            var dayStart = date.ToDateTime(TimeOnly.MinValue).ToUtc(business.TimeZone);
            var dayEnd = dayStart.AddDays(1);
            var staffList= await _context.Staff.Where(x=>x.BusinessId==business.Id && x.IsActive
                 && x.StaffServices.Any(ss => ss.ServiceId == serviceId))
                 .WhereIf(staffId>0, x=>x.Id==staffId)
                 .Include(x=>x.WorkingHours.Where(w=>w.DayOfWeek==date.DayOfWeek))
                 .Include(x => x.TimeOffs.Where(t => t.StartAt < dayEnd && t.EndAt > dayStart))
                 .Include(x => x.Appointments.Where(a => a.StartAt < dayEnd && a.EndAt > dayStart && a.Status != appointmentStatus.cancelled && a.Status!=appointmentStatus.notComing))
                 .ToListAsync();

            if (staffList.Count == 0)
                throw new KeyNotFoundException("Çalışan bulunamadı");
            
            var slotMinutes= business.SlotMinutes;
            var serviceMinutes=service.DurationMinutes+service.BufferMinutes;
            var now= TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow,business.TimeZone);

            foreach(var staff in staffList)
            {
                foreach(var workingHour in staff.WorkingHours)
                {
                    var workStart = date.ToDateTime(workingHour.StartTime);
                    var workEnd = date.ToDateTime(workingHour.EndTime);
                    for(var start=workStart; start.AddMinutes(serviceMinutes)<=workEnd ; start = start.AddMinutes(slotMinutes))
                    {
                        var end= start.AddMinutes(serviceMinutes);
                        var startUtc=start.ToUtc(business.TimeZone);
                        var endUtc=end.ToUtc(business.TimeZone);
                        if(start<now)
                            continue;
                        if(staff.Appointments.Any(x=>x.StartAt<endUtc && x.EndAt>startUtc)) 
                            continue;
                        if(staff.TimeOffs.Any(x=>x.StartAt<endUtc && x.EndAt>startUtc))
                            continue;
                        
                        timeSlot.Add(start.ToString("HH:mm"));

                    }
                }
            }
            return timeSlot.Distinct().ToList();
            

        }
    }
}