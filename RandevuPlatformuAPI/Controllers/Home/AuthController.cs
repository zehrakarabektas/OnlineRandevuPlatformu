using System.Globalization;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuAPI.Dto;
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
            var suggestSlugs=new List<string>();
            foreach(var s in slugs)
            {
                var result=await _businessService.IsBusinessAsync(s);
                if (result == false)
                {
                    suggestSlugs.Add(s);
                }
            }
            return Ok(suggestSlugs);
        }
        [HttpPost("/refresh")]
        public async Task<IActionResult> RefreshAuth(RefreshTokenDto refreshToken)
        {
            try
            {
                var result=await _authService.RefreshAuth(refreshToken);
                return Ok(result);
            }catch(UnauthorizedAccessException e)
            {
                return Unauthorized(new {message= e.Message});
            }
        }
        [HttpPost("/logout")]
        public async Task<IActionResult> Logout(RefreshTokenDto refreshToken)
        {
            await _authService.LogOut(refreshToken);
            return Ok("Çıkış başarılı şekilde gerçekleştirildi.");
        }
        
    }
}