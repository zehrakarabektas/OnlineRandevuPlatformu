using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Services.Availability.AvailabilityRules
{
    public class AppointmentRules : IAvailabilityRule
    {
        public readonly ApiContext _context;
        private static readonly CultureInfo Tr = new("tr-TR");

        public AppointmentRules(ApiContext context)
        {
            _context = context;
        }

        public async Task<AvailabilityResult> ControleAsync(AvailabilityContext availabilityContext)
        {
            var rule=_context.Appointments.Where(x=>x.BusinessId==availabilityContext.BusinessId 
                    && x.StaffId==availabilityContext.StaffId 
                    &&x.StartAt<availabilityContext.EndAt && x.EndAt>availabilityContext.StartAt
                    && x.Status!= appointmentStatus.cancelled &&x.Status!=appointmentStatus.notComing
                    );

            if (availabilityContext.AppointmentId != null)
            {
                rule=rule.Where(X=>X.Id != availabilityContext.AppointmentId);
            }
            var appointment= await rule.AnyAsync();
            if (appointment != false)
            {
                var appointments=await rule.OrderBy(x => x.StartAt)
                .Select(x => new
                {
                    x.StartAt,
                    x.EndAt,
                    Customer = x.Customer.FullName,
                    Service = x.Service.Name
                }).ToListAsync();
                var tz = TimeZoneInfo.FindSystemTimeZoneById(availabilityContext.TimeZone?? "Europe/Istanbul");

                var details = appointments.Select(a =>
                {
                    var start = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(a.StartAt, DateTimeKind.Utc), tz);
                    var end = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(a.EndAt, DateTimeKind.Utc), tz);

                    var parts = new List<string>
                    {
                        string.IsNullOrWhiteSpace(a.Customer) ? "Müşteri" : a.Customer,   // ilk parça: arayüz kalın yazar
                        start.ToString("ddd d MMM", Tr),
                        $"{start:HH:mm}–{end:HH:mm}"
                    };
                    if (!string.IsNullOrWhiteSpace(a.Service))
                    {
                        parts.Add(a.Service);
                    }

                    return string.Join(" · ", parts);
                }).ToList();
                
                return AvailabilityResult.Fail(
                    code:"APPOINTMENT_CONFLICT",
                    message:"Başka bir randevu ile çakışmakta.",
                    details: details

                );
            }
            return AvailabilityResult.Success();
        }
    }
}