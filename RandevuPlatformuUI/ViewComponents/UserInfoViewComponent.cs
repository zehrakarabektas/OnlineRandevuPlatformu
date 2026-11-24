using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RandevuPlatformuUI.Dto.User;

namespace RandevuPlatformuUI.ViewComponents
{
    public class UserInfoViewComponent:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UserInfoViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        /*public async Task<IViewComponentResult> InvokeAsync()
        {
            var client= _httpClientFactory.CreateClient("RandevuApi");
            var user= new GetUserDto();
            var response= await client.GetAsync("/user");
            if (response.IsSuccessStatusCode)
            {
                user=await  response.Content.ReadFromJsonAsync<GetUserDto>()?? new GetUserDto();
            }
            return View(user);
        }*/
        public IViewComponentResult Invoke(string part = "Default")
        {
            var user = new GetUserDto
            {
                UserName = HttpContext.User.FindFirstValue("name"),          
                BusinessName = HttpContext.User.FindFirstValue("businessName"),
                Slug = HttpContext.User.FindFirstValue("slug")
            };
            return View(part,user);
        }
    }
}