using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;

namespace RandevuPlatformuAPI.Hubs
{
    [Authorize]
    public class SignalRHub:Hub
    {
        private readonly ApiContext _context;
        public SignalRHub(ApiContext context) 
        {
             _context = context; 
        }
        public override async Task OnConnectedAsync()
        {
            var businessId=Context.User?.FindFirst("businessId")?.Value;
            if (businessId != null && Context.User!.IsInRole("1"))
                await Groups.AddToGroupAsync(Context.ConnectionId, $"business-{businessId}");
            
            var user = Context.User!;
            if (int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            {
                var staffId = await _context.Staff
                    .Where(s => s.UserId == userId).Select(s => (int?)s.Id).FirstOrDefaultAsync();
                if (staffId != null)
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"staff-{staffId}");
            }

            await base.OnConnectedAsync();
        }

       
    }
}