using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using RandevuPlatformuAPI.Dto.EmailLogsDto;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IEmailLogsService
    {
        Task CreateEmailLogs(CreateEmailLogsDto createEmailLogsDto);
        Task UpdateStatusEmailLogs(int appointmentId);
        Task<List<int>> GetEmailLogIdList();
        Task<EmailLog?> GetEmailLogById(int id);
        Task SendMailLogs();

    }
}