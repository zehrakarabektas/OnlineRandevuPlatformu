using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Background
{
    public class EmailBackground : BackgroundService
    {
        private readonly ILogger<EmailBackground> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public EmailBackground(ILogger<EmailBackground> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Mail gonderme servisi baslatildi");
            using var timer= new PeriodicTimer(TimeSpan.FromSeconds(15));
            do
            {
                try
                {
                    _logger.LogInformation("Mailler gönderiliyor");
                    await using var scope= _scopeFactory.CreateAsyncScope();
                    var mailLog = scope.ServiceProvider.GetRequiredService<IEmailLogsService>();
                    await mailLog.SendMailLogs();
                    
                }catch
                {
                    _logger.LogInformation("Mail gonderme durduruldu.");
                }
            }
            while(await timer.WaitForNextTickAsync(stoppingToken));
            
        }
    }
}