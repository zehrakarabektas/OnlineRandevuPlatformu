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
        Task<GetServiceByIdDto> GetServiceByIdAsync(int serviceId,int businessId);
        Task CreateServiceAsync(int businessId,CreateServiceDto createServiceDto);
        Task UpdateServiceAsync(int businessId,UpdateServiceDto updateServiceDto);
        Task IsActiveServiceAsync(int id);
        
    }
}