using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Services.Availability.AvailabilityRules
{
    public class CustomerRules:IAvailabilityRule
    {
        private readonly ApiContext _context;

        public CustomerRules(ApiContext context)
        {
            _context = context;
        }

        public async Task<AvailabilityResult> ControleAsync(AvailabilityContext availabilityContext)
        {
            if (availabilityContext.CustomerId == null)
                return AvailabilityResult.Success();

            var conflict=await _context.Appointments.Where(x=>x.BusinessId==availabilityContext.BusinessId
                &&x.CustomerId==availabilityContext.CustomerId
                && x.StartAt < availabilityContext.EndAt && x.EndAt > availabilityContext.StartAt
                && x.Status != appointmentStatus.cancelled && x.Status != appointmentStatus.notComing)
                .WhereIf(availabilityContext.AppointmentId != null, x => x.Id != availabilityContext.AppointmentId).AnyAsync();

            return conflict
                ? AvailabilityResult.Fail("CUSTOMER_CONFLICT", "Bu saatte zaten bir randevunuz var.")
                : AvailabilityResult.Success();
        }
    }
}