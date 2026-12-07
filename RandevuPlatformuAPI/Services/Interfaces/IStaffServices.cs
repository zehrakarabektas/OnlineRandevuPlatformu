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
        Task<GetStaffByIdDto> GetStaffById(int businessId,int staffId);
        Task<GetStaffCalendarDto> GetStaffDetail(int businessId,int userId);
        Task CreateStaffAsync(int businessId,CreateStaffDto createStaff);
        Task UpdateStaffAsync(int businessId,UpdateStaffDto updateStaff);
        Task DeleteStaffAsync(int businessId,int staffId);
        Task<List<ListServiceStaffDto>> GetServiceStaffAsync(string url_adi,int serviceId);
        Task IsActiveStaffAsync(int id);
        Task<List<GetStaffCalendarDto>> GetListStaffCalendarAsync(int businessId);
       


    }
}