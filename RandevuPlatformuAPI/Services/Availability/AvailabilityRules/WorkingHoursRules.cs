using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;

namespace RandevuPlatformuAPI.Services.Availability.AvailabilityRules
{
    public class WorkingHoursRules : IAvailabilityRule
    {
        private readonly ApiContext _context;

        public WorkingHoursRules(ApiContext context)
        {
            _context = context;
        }
        //burda randevu saati çalışma saatleri içinde mi diye bakılcak hazırlık + işlem suresi ile
        public async Task<AvailabilityResult> ControleAsync(AvailabilityContext availabilityContext)
        {
            var tz=TimeZoneInfo.FindSystemTimeZoneById(availabilityContext.TimeZone?? "Europe/Istanbul");
            var result= await _context.WorkingHours.Where(x=>x.StaffId==availabilityContext.StaffId&&
                x.DayOfWeek==availabilityContext.StartAt.DayOfWeek 
                && x.StartTime<=TimeOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(availabilityContext.StartAt,tz))
                && x.EndTime>=TimeOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(availabilityContext.EndAt,tz))).AnyAsync();

            if(result!= false)
            {
                return AvailabilityResult.Fail(
                    code:"NOTIN_WORKING_HOURS",
                    message:"Çalışma saatleri dışı."
                );
            }
            
            return AvailabilityResult.Success();
        }

        //09 12 arası calısan biri olsun mesela 10 ile 13 arası randevu almak isterse  baslangıc saati baslangıc saatinden buyuk
        //bitis saati bitis saatinden kucuk olmalı
    }
}