using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace RandevuPlatformuAPI.Hubs
{
    [Authorize]
    public class SignalRHub:Hub
    {
        public override async Task OnConnectedAsync()
        {
            var businessId=Context.User?.FindFirst("businessId")?.Value;
            if (businessId != null)
            await Groups.AddToGroupAsync(Context.ConnectionId, $"business-{businessId}");

            await base.OnConnectedAsync();
        }

       
    }
}