using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Services.Availability
{
    public interface IAvailabilityRule
    {
        Task<AvailabilityResult> ControleAsync(AvailabilityContext availabilityContext);
    }
}