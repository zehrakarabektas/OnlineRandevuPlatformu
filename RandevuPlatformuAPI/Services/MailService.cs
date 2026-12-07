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


        public MailService(IConfiguration configuration)
        {
            _configuration = configuration;
            _host=_configuration["EmailSettings:Host"];
            _enableSsl=true;
            _port=587;
            _senderEmail=_configuration["EmailSettings:senderMail"];
            _senderPassword=_configuration["EmailSettings:senderPassword"];
        }
        public SmtpClient CreateSmtpClient()
        {
            return new SmtpClient(_host, _port)
            {
                Credentials = new NetworkCredential(_senderEmail, _senderPassword),
                EnableSsl = _enableSsl
            };
        }

        public async Task SendMailAsync(string userMail, string subject, string businessName, string cancelToken)
        {
            try
            {
                using var smtp=CreateSmtpClient();
                var mail =new MailMessage(_senderEmail,userMail)
                {
                    Subject= subject,
                    IsBodyHtml=true,
                    Body=$@"
                <html>          //body olarak eklenebilir ayrı  ayrı yazmak yerine
                    <body>
                        <h3 style='text-align:center;'>{businessName} İşletme Randevu İşlemi</h3>
                        <p style='text-align:center;'>Online Randevu Platformu  sitesinde {businessName} işletmesinden oluşturduğunuz {cancelToken} numaralı randevunuz başarılı şekilde oluşturuldu. Web sitesi üzerinden randevu numaranızla iptal/güncelleme işlemleri gerçekleştirebilirsiniz.</p>
                       
                        <p style='text-align:center; font-size: 24px; color:  #430202; font-weight: bold;'> Sayfaya gitmek için tıklayınız.</p> // yonlendirme butonu 
                    </body>
                </html>"
                };
                await smtp.SendMailAsync(mail);
                
            }
            catch (System.Exception)
            {
                
                throw new NotImplementedException("Eposta gönderilemedi!");
            }
           
            
        }

        public Task SendMailAsync(string[] usersMail, string subject, string body)
        {
            throw new NotImplementedException();
        }

        public Task SendMailAsync(string userMail, string subject, string body)
        {
            throw new NotImplementedException();
        }

        public async Task SendPasswordMailAsync(string userMail, string password)
        {
            try
            {
                using var smtp= CreateSmtpClient();

                var mail= new MailMessage(_senderEmail, userMail)
                {
                    Subject="Kullanıcı oluşturma",
                    IsBodyHtml=true,
                    Body=$@"
                <html>
                    <body>
                        <h3 style='text-align:center;'>Kullanıcı Açma İşlemi</h3>
                        <p style='text-align:center;'>Online Randevu Platformu  sitesinde şirketiniz tarafından kullanıcı girişiniz oluşturuldu</p>
                        <p style='text-align:center; font-size: 24px; color:  #430202; font-weight: bold;'>Yeni şifreniz: {password}</p>
                    </body>
                </html>"
                };
                await smtp.SendMailAsync(mail);
            }
            catch (System.Exception)
            {
                
                throw new NotImplementedException("Eposta gönderilemedi.");
            }
        }
    }
}