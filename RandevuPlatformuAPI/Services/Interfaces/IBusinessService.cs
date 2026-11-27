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
        Task<int> GetBusinessIdAsync(string slug);
        Task UpdateBusinessAsync(int businessId,UpdateBusinessSettingsDto business);
        Task<AppointmentPageDto> BusinessAppointmentPage(string url_adi);
        Task<List<string>> BusinessAppointmentHour(string url_adi,int serviceId,int? staffId,DateOnly date);

    }
}