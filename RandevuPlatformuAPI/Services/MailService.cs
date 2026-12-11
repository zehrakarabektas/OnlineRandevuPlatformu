using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class MailService : IMailService
    {
        private readonly IConfiguration _configuration;
        private readonly string? _host;
        private readonly int _port;
        private readonly string? _senderEmail;
        private readonly string? _senderPassword;
        private bool _enableSsl;
        private readonly ILogger<MailService> _logger;


        public MailService(IConfiguration configuration, ILogger<MailService> logger)
        {
            _configuration = configuration;
            _host = _configuration["EmailSettings:Host"];
            _enableSsl = true;
            _port = 587;
            _senderEmail = _configuration["EmailSettings:senderMail"];
            _senderPassword = _configuration["EmailSettings:senderPassword"];
            _logger = logger;
        }
        public SmtpClient CreateSmtpClient()
        {
            return new SmtpClient(_host, _port)
            {
                Credentials = new NetworkCredential(_senderEmail, _senderPassword),
                EnableSsl = _enableSsl
            };
        }
        public async Task SendMailAsync(string sentUser, string subject, string body)
        {
            try
            {
                using var smtp = CreateSmtpClient();
                var mail = new MailMessage(_senderEmail, sentUser)
                {
                    Subject = subject,
                    IsBodyHtml = true,
                    Body = body
                };
                await smtp.SendMailAsync(mail);

            }
            catch (Exception ex)
            {
                Console.WriteLine("MAIL HATASI: " + ex.ToString());   // geçici
                _logger.LogError(ex, "Mail gönderilemedi: {To}", sentUser);
                throw new InvalidOperationException("E-posta gönderilemedi.", ex);
            }
        }
       

        public Task SendMailAsync(string[] usersMail, string subject, string body)
        {
            throw new NotImplementedException();
        }


    }
}