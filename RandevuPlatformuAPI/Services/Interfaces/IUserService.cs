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
    }
}