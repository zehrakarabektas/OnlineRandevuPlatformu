using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Services.Availability
{
    public interface IAvailabilityChains
    {
        Task<AvailabilityResult> AppointmentAsync(AvailabilityContext availabilityContext);
        Task<AvailabilityResult> TimeOffAsync(AvailabilityContext availabilityContext);
    }
}
