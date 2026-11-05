using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.BusinessDto;
using RandevuPlatformuAPI.Dto.HomeDto;
using RandevuPlatformuAPI.Dto.Login;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Controllers.Home
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("giris")]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto logindto)
        {
            var result =await _authService.Login(logindto);
            return Ok(result);

        }
        [HttpPost("kayit")]
        public async Task<ActionResult<LoginResponseDto>> Register(CreateBusinessDto businessdto)
        {
            var result=await _authService.Register(businessdto);
            return Ok(result);
            
        }
        
    }
}