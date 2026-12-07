using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.ServicesDto;
using RandevuPlatformuAPI.Dto.StaffDto;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IServiceServices
    {
        Task<List<ListServicesDto>> GetAllServiceAsync(int businessId);
        Task<ServiceDetailDto> GetServiceByIdAsync(int id);
        Task CreateServiceAsync(CreateServiceDto createServiceDto);
        Task UpdateServiceAsync(UpdateServiceDto updateServiceDto);
        Task DeleteServiceAsync(int id);
        
    }
}