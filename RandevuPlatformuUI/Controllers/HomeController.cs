using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuUI.Dto;
using RandevuPlatformuUI.Dto.User;


namespace RandevuPlatformuUI.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
    [HttpGet("/giris")]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var role = User.FindFirstValue("role");
            return role switch
            {
                "1" => Redirect("/panel"),
                "2" => Redirect("/takvimim"),
                _ => Redirect("/")
            };
        }
        return View();
    }
    [HttpPost("/giris")]
    public async Task<IActionResult> Login(LoginDto login,bool rememberMe)
    {
        var client = _httpClientFactory.CreateClient("RandevuApi");

        var response = await client.PostAsJsonAsync("/giris", login);
        if (!response.IsSuccessStatusCode)
        {
            var message = "E-posta veya şifre hatalı.";
            try
            {
                var error = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
                if (error != null && error.TryGetValue("message", out var m) && !string.IsNullOrWhiteSpace(m))
                    message = m;
            }
            catch { }  
        
            ModelState.AddModelError("", message);
            return View(login);
        }

        var jsonString = await response.Content.ReadAsStringAsync();
        var json = JsonSerializer.Deserialize<LoginResponseDto>(jsonString);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwt = tokenHandler.ReadJwtToken(json.token);
        var claims = jwt.Claims.ToList();
        claims.Add(new Claim("access_token", json.token));   // token'ın kendisi de içeride
        claims.Add(new Claim("refresh_token",json.refreshToken));

        var identity = new ClaimsIdentity(claims, "cookie", "name", "role");
        await HttpContext.SignInAsync("cookie", new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = jwt.ValidTo.AddHours(1)     
            });

        var role = jwt.Claims.FirstOrDefault(c => c.Type == "role")?.Value;
        return role switch
        {
            "1" => Redirect("/panel"),
            "2" => Redirect("/takvimim"),
            _ => Redirect("/")
        };

    }
    [HttpPost("/cikis")]
    public async Task<IActionResult> Logout()
    {
        var client = _httpClientFactory.CreateClient("RandevuApiRefresh");
        var refreshToken= HttpContext.User.FindFirstValue("refresh_token");
        await client.PostAsJsonAsync("/logout",new{Token=refreshToken});
        await HttpContext.SignOutAsync("cookie");
        return Redirect("/giris");
    }
    
    
    [HttpGet("/kayit")]
    public IActionResult Register()
    {
        return View();
    }
    [HttpPost("/kayit")]
    public async Task<IActionResult> Register(RegisterDto register)
    {
        var client = _httpClientFactory.CreateClient("RandevuApi");
        var response = await client.PostAsJsonAsync("/kayit", register);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            return new ContentResult
            {
                Content = body,
                ContentType = "application/json",
                StatusCode = (int)response.StatusCode
            };
        }
        var jsonString = await response.Content.ReadAsStringAsync();
        var json = JsonSerializer.Deserialize<LoginResponseDto>(jsonString);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwt = tokenHandler.ReadJwtToken(json.token);
        var claims = jwt.Claims.ToList();
        claims.Add(new Claim("access_token", json.token));   // token'ın kendisi de içeride
        claims.Add(new Claim("refresh_token",json.refreshToken));

        var identity = new ClaimsIdentity(claims, "cookie", "name", "role");
        await HttpContext.SignInAsync("cookie", new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = false,
                ExpiresUtc = jwt.ValidTo.AddHours(1)        
            });

        var role = jwt.Claims.FirstOrDefault(c => c.Type == "role")?.Value;
        var url = role switch
        {
            "1" => "/panel/hizmetler",
            "2" => "/PanelStaff",
            _ => "/"
        };
        return Json(new { redirect = url });
    }
    [HttpGet("/slug")]
    public async Task<IActionResult> SuggestionSlug(string businessName)
    {
        var client=_httpClientFactory.CreateClient("RandevuApi");
        var response=await client.GetAsync($"/slug?businessName={Uri.EscapeDataString(businessName)}");
        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode);
        }
        var slugList = await response.Content.ReadFromJsonAsync<List<string>>() ?? new List<string>();
        return Json(slugList);
    }
    [HttpGet("/url-check")]
    public async Task<IActionResult> CheckSlug(string slug)
    {
        var client=_httpClientFactory.CreateClient("RandevuApi");
        var response=await client.GetAsync($"/url-check?slug={Uri.EscapeDataString(slug)}");
        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode);
        }
        var result= await response.Content.ReadAsStringAsync();
        return Content(result, "application/json");
    }
    [HttpGet("/eposta-check")]
    public async Task<IActionResult> CheckEmail(string email)
    {
        var client=_httpClientFactory.CreateClient("RandevuApi");
        var response=await client.GetAsync($"/eposta-check?eposta={Uri.EscapeDataString(email)}");
        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode);
        }
        var result= await response.Content.ReadAsStringAsync();
        return Content(result, "application/json");
    }

    [HttpGet("/hub-token")]
    [Authorize]
    public IActionResult HubToken()
    {
        var token = User.FindFirstValue("access_token");
        if (string.IsNullOrEmpty(token))
        {
            return Unauthorized();
        }   
        return Content(token);
    }
    [HttpGet("/profilim")]
    [Authorize]
    public async Task<IActionResult> GetMyProfile()
    {
        var client=_httpClientFactory.CreateClient("RandevuApi");
        var response=await client.GetAsync("/profilim");
        if (!response.IsSuccessStatusCode)
        {
            return View("Error");
        }
        var profile= await response.Content.ReadFromJsonAsync<GetProfileDto>();
        return View("MyProfile", profile);
    }
    [HttpPost("/profilim/guncelle")]
    [Authorize]
    public async Task<IActionResult> UpdateProfile(UpdateProfileDto updateProfileDto)
    {
        var client=_httpClientFactory.CreateClient("RandevuApi");
        var response=await client.PostAsJsonAsync("/profilim/guncelle",updateProfileDto);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            return new ContentResult
            {
                StatusCode = (int)response.StatusCode,
                Content = string.IsNullOrWhiteSpace(body) ? "İzin silinemedi." : body,
                ContentType = "text/plain; charset=utf-8"
            };
        }
        return Ok();
    }
    [HttpPost("/profilim/sifre/guncelle")]
    [Authorize]
    public async Task<IActionResult> UpdatePassword(UpdatePasswordDto updatePasswordDto)
    {
        var client = _httpClientFactory.CreateClient("RandevuApi");
        var response = await client.PatchAsJsonAsync("/profilim/sifre/guncelle", updatePasswordDto);
         if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            return new ContentResult
            {
                StatusCode = (int)response.StatusCode,
                Content = string.IsNullOrWhiteSpace(body) ? "İzin silinemedi." : body,
                ContentType = "text/plain; charset=utf-8"
            };
        }
        await HttpContext.SignOutAsync("cookie");
        return Redirect("/giris");
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View("Error");
    }
    
    
}
