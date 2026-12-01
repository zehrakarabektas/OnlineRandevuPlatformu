using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Services.Availability.AvailabilityRules
{
    public class TimeOffRules : IAvailabilityRule
    {
        private readonly ApiContext _context;

        public TimeOffRules(ApiContext context)
        {
            _context = context;
        }
        // time off 21 kasım olsun o zaman end at kucuk olmalı start at de timeoff end atten buyuk olmalıki cakısma olmasın
        public async Task<AvailabilityResult> ControleAsync(AvailabilityContext availabilityContext)
        {
            var rule= _context.TimeOffs.Where(x=>x.StaffId==availabilityContext.StaffId && x.StartAt<availabilityContext.EndAt 
                && x.EndAt>availabilityContext.StartAt && x.Status==TimeOffStatus.approved); // yeni ekledim statusu sorun cıkarsa burda unutma

            if (availabilityContext.TimeOffId != null)
            {
                rule=rule.Where(x=>x.Id!=availabilityContext.TimeOffId);
            }

            var timeoff=await rule.AnyAsync();
            if (timeoff != false)
            {
                return AvailabilityResult.Fail(
                    code:"TIME_OFF_CONFLICT",
                    message:"Çalışanın izin zamanı bulunmaktadır.");
            }
            return AvailabilityResult.Success();
        }
    }
}