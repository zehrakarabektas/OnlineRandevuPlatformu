using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.EmailLogsDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class EmailLogsService : IEmailLogsService
    {
        private readonly ApiContext _context;

        public EmailLogsService(ApiContext context)
        {
            _context = context;
        }

        public async Task CreateEmailLogs(CreateEmailLogsDto createEmailLogsDto)
        {
            if (createEmailLogsDto == null)
            {
                throw new NotImplementedException();
            }
            //var emailLogs= new EmailLog
        
            
        }

        public Task<UpdateEmailLogsDto> UpdateEmailLogs(UpdateEmailLogsDto emailLogsDto)
        {
            throw new NotImplementedException();
        }
    }
}