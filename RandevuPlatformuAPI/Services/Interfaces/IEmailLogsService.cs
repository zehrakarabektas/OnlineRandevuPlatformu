using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using RandevuPlatformuAPI.Dto.EmailLogsDto;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IEmailLogsService
    {
        Task CreateEmailLogs(CreateEmailLogsDto createEmailLogsDto);
        Task<UpdateEmailLogsDto> UpdateEmailLogs(UpdateEmailLogsDto emailLogsDto);

    }
}