using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Services.Availability.AvailabilityRules;

namespace RandevuPlatformuAPI.Services.Availability
{
    public class AvailabilityChains:IAvailabilityChains
    {
        private readonly IReadOnlyList<IAvailabilityRule> _appointment;
        private readonly IReadOnlyList<IAvailabilityRule> _timeoffs;

        public AvailabilityChains(AppointmentRules appointmentRules,CustomerRules customerRules,TimeOffRules timeOffRules,TimeSlotRules timeSlotRules,WorkingHoursRules workingHoursRules)
        {
            _appointment = new IAvailabilityRule[] {timeSlotRules,customerRules,workingHoursRules,timeOffRules,appointmentRules};
            _timeoffs = new IAvailabilityRule[] {timeSlotRules,timeOffRules,appointmentRules};
        }
        public Task<AvailabilityResult> AppointmentAsync(AvailabilityContext availabilityContext)    => ControlRunAsync(_appointment, availabilityContext);
        public Task<AvailabilityResult> TimeOffAsync(AvailabilityContext availabilityContext) => ControlRunAsync(_timeoffs, availabilityContext);

        private static async Task<AvailabilityResult> ControlRunAsync(IEnumerable<IAvailabilityRule> rules, AvailabilityContext availabilityContext)
        {
            foreach (var rule in rules)
            {
                var result = await rule.ControleAsync(availabilityContext);
                if (!result.IsSuccess) return result;  
            }
            return AvailabilityResult.Success();
        }

      
    }
}