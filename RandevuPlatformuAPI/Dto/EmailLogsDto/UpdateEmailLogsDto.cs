using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.EmailLogsDto
{
    public class UpdateEmailLogsDto
    {
        public int Id{get;set;}
        public int AppointmentId{get;set;}
        public EmailLogType Type{get;set;}
        public string? ToEmail{get;set;}
        public DateTime ScheduleAt{get;set;}
        public EmailLogStatus Status{get;set;}
        public DateTime SentAt{get;set;}
        public int RetyCount{get;set;}
        public string? Error{get;set;}
    }
}