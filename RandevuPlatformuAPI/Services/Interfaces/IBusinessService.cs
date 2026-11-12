using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.BusinessDto;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IBusinessService
    {
        Task<bool> IsBusinessAsync(string slug);
        Task<BusinessSettingsDto> GetBusinessAsync(int id);

        Task UpdateBusinessAsync(BusinessSettingsDto business);
        Task<AppointmentPageDto> BusinessAppointmentPage(string url_adi);

    }
}