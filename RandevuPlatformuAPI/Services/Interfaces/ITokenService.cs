using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface ITokenService
    {
        (string token,int minute) AccessToken(User user);
        string RefresfhToken();

    }
}