using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.CustomerDto;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Dto.AppointmentDto
{
    public class AppointmentDetailDto
    {
        public int Id{get;set;}
        public required CustomerInfoDto CustomerInfo{get;set;}
        public string? Staff{get;set;}
        public string? StaffColor{get;set;}
        public required string ServiceInfo{get;set;}
        public string? CustomerNote{get;set;}
        public appointmentStatus Status{get;set;}
        public DateTime StartAt{get;set;}
        public DateTime EndAt{get;set;}
        public decimal Price{get;set;}
        public int? RewardDiscountRate { get; set; }
        
    }
}