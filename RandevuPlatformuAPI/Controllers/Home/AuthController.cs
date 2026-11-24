using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto.BusinessDto;
using RandevuPlatformuAPI.Dto.HomeDto;
using RandevuPlatformuAPI.Dto.Login;
using RandevuPlatformuAPI.Services.Interfaces;
using RandevuPlatformuAPI.Templates;

namespace RandevuPlatformuAPI.Controllers.Home
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IBusinessService _businessService;
        private readonly IUserService _userService;
        public AuthController(IAuthService authService, IBusinessService businessService, IUserService userService)
        {
            _authService = authService;
            _businessService = businessService;
            _userService = userService;
        }

        [HttpPost("/giris")]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto logindto)
        {
            try
            {
                var result =await _authService.Login(logindto);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)      
            {
                return Unauthorized(new { message = ex.Message });          
            }
            catch (InvalidOperationException ex)     
            {
                return StatusCode(429, new { message = ex.Message });       
            }
            
            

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
        public async Task<IActionResult> UrlSuggest(string businessName)
        {
            var slugs=SuggestionToSlug.SuggestionListSlug(businessName);
            foreach(var s in slugs)
            {
                var result=await _businessService.IsBusinessAsync(s);
                if (result == false)
                {
                    return Ok(s);
                }
            }
            return Ok();
        }
        
    }
}