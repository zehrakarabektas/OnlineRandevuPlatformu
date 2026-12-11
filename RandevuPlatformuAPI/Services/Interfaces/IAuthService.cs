using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto;
using RandevuPlatformuAPI.Dto.BusinessDto;
using RandevuPlatformuAPI.Dto.HomeDto;
using RandevuPlatformuAPI.Dto.Login;
using RandevuPlatformuAPI.Dto.Users;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> Login(LoginRequestDto user);
        Task<LoginResponseDto> Register(CreateBusinessDto business);
        Task<LoginResponseDto> RefreshAuth(RefreshTokenDto refreshToken);
        Task LogOut(RefreshTokenDto refreshToken);
    }
}