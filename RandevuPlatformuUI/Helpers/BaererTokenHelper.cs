using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using RandevuPlatformuUI.Dto;

namespace RandevuPlatformuUI.Helpers
{
    public class BaererTokenHelpers : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHttpClientFactory _httpClientFactory;

        public BaererTokenHelpers(IHttpContextAccessor httpContextAccessor, IHttpClientFactory httpClientFactory)
        {
            _httpContextAccessor = httpContextAccessor;
            _httpClientFactory = httpClientFactory;
        }

        protected override async  Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = _httpContextAccessor.HttpContext?.User.FindFirstValue("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                var expires = new JwtSecurityTokenHandler().ReadJwtToken(token).ValidTo;
                Console.WriteLine($">>> Token bitiş: {expires}, şimdi: {DateTime.UtcNow}");
                if (expires < DateTime.UtcNow.AddMinutes(5))
                {
                    token = await RefreshToken();
                }
            }
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return await base.SendAsync(request, cancellationToken);
        }
        public async Task<string?> RefreshToken()
        {
            var http = _httpContextAccessor.HttpContext;
            var refreshToken = http?.User.FindFirstValue("refresh_token");
            if (http == null || string.IsNullOrEmpty(refreshToken))
            {
                return null;
            }

            var client = _httpClientFactory.CreateClient("RandevuApiRefresh");
            var response = await client.PostAsJsonAsync("/refresh", new { Token = refreshToken });
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($">>>> Response:{response}");
                await client.PostAsJsonAsync("/logout",new{Token=refreshToken});
                await http.SignOutAsync("cookie");
                return null;
            }

            var jsonString = await response.Content.ReadAsStringAsync();
            var json = JsonSerializer.Deserialize<LoginResponseDto>(jsonString);
            if (json == null || string.IsNullOrEmpty(json.token))
            {
                await http.SignOutAsync("cookie");
                return null;
            }

            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(json.token);
            var claims = jwt.Claims.ToList();
            claims.Add(new Claim("access_token", json.token));
            claims.Add(new Claim("refresh_token", json.refreshToken ?? refreshToken));

            var identity = new ClaimsIdentity(claims, "cookie", "name", "role");

            await http.SignInAsync("cookie", new ClaimsPrincipal(identity), new AuthenticationProperties
            {
                ExpiresUtc = jwt.ValidTo.AddHours(1)
            });
            http.User = new ClaimsPrincipal(identity);
            return json.token;
        }
    }
}