using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuUI.Dto;


namespace RandevuPlatformuUI.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(IHttpClientFactory client)
    {
        _httpClientFactory = client;
    }
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
    [HttpGet("/giris")]
    public IActionResult Login()
    {
        return View();
    }
    [HttpPost("/giris")]
    public async Task<IActionResult> Login(LoginDto login)
    {
        var client = _httpClientFactory.CreateClient("RandevuApi");

        var response = await client.PostAsJsonAsync("/giris", login);
        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode);
        }

        var jsonString = await response.Content.ReadAsStringAsync();
        var json = JsonSerializer.Deserialize<LoginResponseDto>(jsonString);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwt = tokenHandler.ReadJwtToken(json.token);
        var claims = jwt.Claims.ToList();
        claims.Add(new Claim("access_token", json.token));   // token'ın kendisi de içeride

        var identity = new ClaimsIdentity(claims, "cookie", "name", "role");
        await HttpContext.SignInAsync("cookie", new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = jwt.ValidTo        
            });

        var role = jwt.Claims.FirstOrDefault(c => c.Type == "role")?.Value;
        return role switch
        {
            "manager" => Redirect("/panel"),
            "staff" => Redirect("/PanelStaff"),
            _ => View("/")
        };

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
            return StatusCode((int)response.StatusCode);
        }
        var jsonString = await response.Content.ReadAsStringAsync();
        var json = JsonSerializer.Deserialize<LoginResponseDto>(jsonString);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwt = tokenHandler.ReadJwtToken(json.token);
        var claims = jwt.Claims.ToList();
        claims.Add(new Claim("access_token", json.token));   // token'ın kendisi de içeride

        var identity = new ClaimsIdentity(claims, "cookie", "name", "role");
        await HttpContext.SignInAsync("cookie", new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = jwt.ValidTo        
            });

        var role = jwt.Claims.FirstOrDefault(c => c.Type == "role")?.Value;
        return role switch
        {
            "manager" => Redirect("/panel"),
            "staff" => Redirect("/PanelStaff"),
            _ => View("/")
        };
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
        var slug=await response.Content.ReadAsStringAsync();
        return Json(slug);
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
}
