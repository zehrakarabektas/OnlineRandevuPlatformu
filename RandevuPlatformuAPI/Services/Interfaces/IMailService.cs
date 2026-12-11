using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IMailService
    {
        //Task SendPasswordMailAsync(string userMail,string password);
        Task SendMailAsync(string userMail, string subject,string body);
        Task SendMailAsync(string[] usersMail, string subject, string body);
    }
}