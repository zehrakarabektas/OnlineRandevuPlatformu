using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class BusinessService : IBusinessService
    {
        private readonly ApiContext _context;

        public BusinessService(ApiContext context)
        {
            _context = context;
        }

        public async Task<bool> IsBusinessAsync(string slug)
        {
            var result= await _context.Businesses.AnyAsync(x=>x.Slug==slug);
            return result;
        }
    }
}