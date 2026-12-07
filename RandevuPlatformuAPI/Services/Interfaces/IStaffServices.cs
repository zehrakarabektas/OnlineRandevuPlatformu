using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.StaffDto;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IStaffServices
    {
        Task<List<ListStaffDto>> GetAllStaffAsync(int businessId);
        Task<GetStaffDto> GetStaffById(int id);
        Task<StaffDetailDto> GetStaffDetail(int id);
        Task CreateStaffAsync(CreateStaffDto createStaff);
        Task UpdateStaffAsync(UpdateStaffDto updateStaff);
        Task DeleteStaffAsync(int staffId);
        Task<List<ListServiceStaffDto>> GetServiceStaffAsync(string url_adi,int serviceId);
       


    }
}