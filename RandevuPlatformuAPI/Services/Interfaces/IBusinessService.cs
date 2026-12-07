using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IBusinessService
    {
        Task<bool> IsBusinessAsync(string slug);
    }
}