using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.DiscountDto;

namespace RandevuPlatformuAPI.Dto.BusinessDto
{
    public class BusinessSettingsDto
    {
        public int Id{get;set;}
        public string? Name{get;set;}
        public string? Phone{get;set;}
        public string? Eposta{get;set;}
        public string? Adress{get;set;}
        public string? Slug{get;set;}
        public string? TimeZone{get;set;}
        public int SlotMinutes{get;set;}
        public int? CancelLimitHours{get;set;}
        public bool RewardEnabled { get; set; }
        public int RewardEveryNthAppointment { get; set; }
        public int RewardDiscountRate { get; set; }

    }
}