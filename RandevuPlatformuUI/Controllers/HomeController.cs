using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuUI.Models;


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
    public async Task<IActionResult> Login(LoginViewModel login)
    {
        var client = _httpClientFactory.CreateClient("RandevuApi");

        var response = await client.PostAsJsonAsync("/giris", login);
        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode);
        }

        var jsonString = await response.Content.ReadAsStringAsync();
        var json=JsonSerializer.Deserialize<LoginResponseViewModel>(jsonString);
        var tokenHandler=new JwtSecurityTokenHandler();
        var jwt=tokenHandler.ReadJwtToken(json.token);
        var role = jwt.Claims
            .FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role")?.Value;
        if(role=="manager")
        {
            return Redirect("/panel");
        }
        else if(role=="staff")
        {
            return Redirect("/takvimim");
        }
        return View();
        
    }
    [HttpGet("/kayit")]
    public IActionResult Register()
    {
        return View();
    }
    [HttpPost("/kayit")]
    public async Task<IActionResult> Register(RegisterViewModel register)
    {
        var client=_httpClientFactory.CreateClient("RandevuApi");
        var response=await client.PostAsJsonAsync("/kayit",register);
        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode);
        }

       return Redirect("/panel");
    }
}
