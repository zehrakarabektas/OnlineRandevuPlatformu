using System.Globalization;
using System.Text.RegularExpressions;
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
        private readonly IBusinessService _businessService;
        private readonly IUserService _userService;

        public AuthController(IAuthService authService,IBusinessService businesService,IUserService userService)
        {
            _authService = authService;
            _businessService=businesService;
            _userService=userService;
        }
        [HttpPost("/giris")]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto logindto)
        {
            var result =await _authService.Login(logindto);
            return Ok(result);

        }
        [HttpPost("/kayit")]
        public async Task<ActionResult<LoginResponseDto>> Register(CreateBusinessDto businessdto)
        {
            var result=await _authService.Register(businessdto);
            return Ok(result);
            
        }

        [HttpGet("/url-check")]
        public async Task<IActionResult> IsUrlCheck(string slug)
        {
            var result=await _businessService.IsBusinessAsync(slug);
            return Ok(new{result, message= !result? "Bu url kullanılabilir" : "Bu url zaten kullanılmakta"});
        }

        [HttpGet("/eposta-check")]
        public async Task<IActionResult> IsePostaCheck(string eposta)
        {
            var result=await _userService.IsUserAsync(eposta);
            return Ok(new{result, message= !result? "Bu eposta kullanılabilir" : "Bu eposta zaten kullanılmakta"});
        }
        [HttpGet("/slug")]
        public static string SuggestionToSlug(string text)
        {
            var slug=text.ToLower(new CultureInfo("tr"))
                .Replace("ı","i").Replace("ü","u").Replace("ö","o")
                .Replace("ş","s").Replace("ğ","g").Replace("ç","c");
            slug=Regex.Replace(slug, "[^a-zA-Z0-9_.]+","");
            return slug.Trim('-');
        }
        
    }
}