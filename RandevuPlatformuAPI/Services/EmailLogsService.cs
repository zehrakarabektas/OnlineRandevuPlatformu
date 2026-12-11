using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.EmailLogsDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;
using RandevuPlatformuAPI.Templates;

namespace RandevuPlatformuAPI.Services
{
    public class EmailLogsService : IEmailLogsService
    {
        private readonly ApiContext _context;
        private readonly IMailService _mailService;

        public EmailLogsService(ApiContext context, IMailService mailService)
        {
            _context = context;
            _mailService = mailService;
        }

        public async Task CreateEmailLogs(CreateEmailLogsDto createEmailLogsDto)
        {
            if (createEmailLogsDto == null)
            {
                throw new KeyNotFoundException("Oluşturulacak mail log bulunamadı.");
            }
            var mailLog=new EmailLog
            {
                Appointment=createEmailLogsDto.Appointment,
                Type=createEmailLogsDto.Type,
                ToEmail=createEmailLogsDto.ToEmail,
                ScheduledAt=createEmailLogsDto.ScheduleAt,
                Status= EmailLogStatus.pending,
                RetryCount=0,

                // gonderilme zamanı gonderildiginde eklencek
                //deneme sayısı gonderilirken guncellencek 3 kez deneme verilcek
                //hata mesajıda gonderilmezse yazıdrılcak
            };
            _context.EmailLogs.Add(mailLog);
           
        }

        public async Task UpdateStatusEmailLogs(int appointmentId)
        {
            var emailLog= await _context.EmailLogs.FirstOrDefaultAsync(x=>x.AppointmentId==appointmentId 
                                        && x.Type==EmailLogType.reminding 
                                        && x.Status==EmailLogStatus.pending);
            if (emailLog != null)
            {
                emailLog.Status=EmailLogStatus.cancelled;
            }
            
        }

        public async Task<List<int>> GetEmailLogIdList()
        {
            return await _context.EmailLogs.Where(x=>x.Status==EmailLogStatus.pending && x.ScheduledAt <= DateTime.UtcNow 
                        && x.RetryCount<3).OrderBy(x=>x.ScheduledAt).Take(30).Select(x=>x.Id).ToListAsync();
            
          
        }
        public async Task<EmailLog?> GetEmailLogById(int id)
        {
            return await _context.EmailLogs
                .Include(x => x.Appointment).ThenInclude(a => a.Business)
                .Include(x => x.Appointment).ThenInclude(a => a.Service)
                .Include(x => x.Appointment).ThenInclude(a => a.Staff)
                .FirstOrDefaultAsync(x => x.Id == id);
        }   

        public async Task SendMailLogs()
        {
            var sendMail = await GetEmailLogIdList();
            foreach (var i in sendMail)
            {
                var emailLog = await GetEmailLogById(i);
                if (emailLog != null )
                {
                    try
                    {
                        
                        string subject, body;
                        if (emailLog.Type == EmailLogType.approved)
                        {
                            (subject, body) = MailTemplates.AppointmentApprove(emailLog.Appointment.Business.Name, emailLog.Appointment.CancelToken.ToString(), emailLog.Appointment.Business.Slug,emailLog.Appointment.RewardDiscountRate);
                        }
                        else if (emailLog.Type == EmailLogType.cancelled)
                        {
                            (subject, body) = MailTemplates.AppointmentCanceled(emailLog.Appointment, emailLog.Appointment.Business.Slug);
                        }
                        else
                        {
                            (subject, body) = MailTemplates.AppointmentReminder(emailLog.Appointment, emailLog.Appointment.Business.Slug);
                        }
                        await _mailService.SendMailAsync(emailLog.ToEmail, subject, body);
                        emailLog.Status = EmailLogStatus.sent;
                        emailLog.SentAt = DateTime.UtcNow;
                        emailLog.Error = null;
                    }
                    catch (Exception expect)
                    {
                        emailLog.RetryCount += 1;
                        emailLog.Error = expect.Message;
                        emailLog.ScheduledAt = DateTime.UtcNow.AddMinutes(5 * emailLog.RetryCount);
                        if (emailLog.RetryCount >= 3)
                        {
                            emailLog.Status = EmailLogStatus.failed;
                        }
                       
                    }
                    await _context.SaveChangesAsync();
                }

            }
            
        }

    }
}       