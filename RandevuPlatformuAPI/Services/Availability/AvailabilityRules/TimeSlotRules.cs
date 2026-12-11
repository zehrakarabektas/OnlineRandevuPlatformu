using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Services.Availability.AvailabilityRules
{
    public class TimeSlotRules : IAvailabilityRule
    {
        public Task<AvailabilityResult> ControleAsync(AvailabilityContext availabilityContext)
        {
            // Başlangıç bitişten önce olmali (eşitlik de geçersiz: 0 dakikalık kayit olmamali)
            if (availabilityContext.StartAt >= availabilityContext.EndAt)
            {
                return Task.FromResult(AvailabilityResult.Fail(
                    code:"INVALID_TIME_RANGE",
                    message:"Bitiş saati başlangıç saatinden sonra olmalı."));
            }

            // Geçmiş saat olmamalı (StartAt UTC olduğu için UtcNow ile karşılaştırabilirim)
            if (availabilityContext.StartAt <= DateTime.UtcNow)
            {
                return Task.FromResult(AvailabilityResult.Fail(
                    code:"PAST_TIME",
                    message:"Geçmiş bir saat için işlem yapılamaz."));
            }

            return Task.FromResult(AvailabilityResult.Success());
        }
        
    }
}