using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.Users;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<bool> IsUserAsync(string eposta);
        Task<int> CreateUser(int businessId,CreateUsersDto createUser);
        Task<GetProfileDto> GetProfile(int userId);
        Task UpdateProfileAsync(int userId, UpdateProfileDto updateProfileDto);
        Task ChangePasswordAsync(int userId, UpdatePasswordDto updatePasswordDto);
    }
}