using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.CustomerDto;
using RandevuPlatformuAPI.Dto.ServicesDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApiContext _context;
        private readonly TimeService _timeService;

        public AppointmentService(ApiContext context,TimeService t)
        {
            _context = context;
            _timeService=t;
        }
        public async Task<AppointmentDetailDto> AppointmentDetail(int id)
        {
            var appoint =await _context.Appointments
                .Include(x=>x.Customer)
                .Include(x=>x.Service)
                .FirstOrDefaultAsync(x=>x.Id==id);
            if (appoint == null)
            {
                throw new NotImplementedException("Randevu bulunamadı!");
            }
            return new AppointmentDetailDto
            {
                Id=appoint.Id,
                CustomerInfo = new CustomerInfoDto 
                {
                    CustomerId=appoint.Customer.Id,
                    FullName=appoint.Customer.FullName,
                    Notes=appoint.Customer.Notes,
                    Phone=appoint.Customer.Phone,
                    Email=appoint.Customer.Email
                },
                ServiceInfo=appoint.Service.Name,
                CustomerNote=appoint.CustomerNotes,
                Status=appoint.Status,
                StartAt=appoint.StartAt,
                EndAt=appoint.EndAt,
                Price=appoint.Price

            };
            
        }

        public async Task<List<BriefAppointmentsDto>> BusinessAppoinment(int businessId, DateTime? datestart, DateTime? dateend, int? staffId, int? serviceId, appointmentStatus? status)
        {
            var business = await _context.Businesses.FindAsync(businessId);
            if (business != null)
            {
                return await _context.Appointments.Where(x => x.BusinessId == businessId)
                    .Include(x=>x.Customer)
                    .Include(x=>x.Service)
                    .Include(x=>x.Staff)
                    .WhereIf(datestart.HasValue && dateend.HasValue,x=>x.StartAt>=datestart&& x.EndAt<=dateend) // birini bos bırakırsa ona gore donebilecek sekilde eklemem lazım
                    .WhereIf(staffId.HasValue,x=>x.StaffId==staffId)
                    .WhereIf(serviceId.HasValue,x=>x.ServiceId==serviceId)
                    .WhereIf(status.HasValue,x=>x.Status==status)
                    .Select(
                        x=> new BriefAppointmentsDto
                        {
                            Date=TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.StartAt,business.TimeZone).ToString()+" - "+ TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.EndAt,business.TimeZone).ToString(),
                            Customer=x.Customer.FullName,
                            Phone=x.Customer.Phone,
                            Service=x.Service.Name,
                            Staff=x.Staff.FullName,
                            Price=x.Price,
                            Status=x.Status
                            
                        }
                    ).ToListAsync();
            }
                   
            throw new NotImplementedException("Randevu bulunamadı!");
        }
        // TAMAMNALANMADI COUNT HESAPLAMALARI YAPILCAK
        public async Task<AppointmentSummaryDto> BusinessSummary(int businessid)
        {
            //var week=EF.Functions.DateParts();
            var appoint = await _context.Appointments.Where(x => x.BusinessId == businessid ).ToListAsync();
            var todayTotal = 0;
            var weekTotal = 0;
            var revenueTotal = 0;
            var canceledTotal = 0;
            return new AppointmentSummaryDto
            {
                TodayAppointmentTotal = todayTotal,
                WeekAppointmentTotal = weekTotal,
                EstimatedRenevue = revenueTotal,
                WeekCanceledAppointmentTotal = canceledTotal
            };
        }

        public async Task<List<BusinessAppointmentDto>> ListBusinessAppointment(int businessId,DateTime? date,int? filterType,int? staffId)
        {
            var business = await _context.Businesses.FindAsync(businessId);
            if (business != null)
            {
                (DateTime start,DateTime end)=_timeService.GetWeekDay(date?? DateTime.UtcNow,filterType?? 0);
                return await _context.Appointments.Where(x => x.BusinessId == businessId&&x.StartAt>=start&& x.EndAt<=end)
                    .Include(x=>x.Customer)
                    .Include(x=>x.Service)
                    .Include(x=>x.Staff)
                    .WhereIf(staffId.HasValue,x=>x.StaffId==staffId)
                    .Select(
                        x=> new BusinessAppointmentDto
                        {
                            StartAt=TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.StartAt,business.TimeZone).ToString(),
                            EndAt=TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.EndAt,business.TimeZone),
                            Customer=x.Customer.FullName,
                            Service=x.Service.Name,
                            Staff=x.Staff.FullName,
                            StaffColor=x.Staff.Color,
                            Status=(appointmentStatus)x.Status,

                        }
                ).ToListAsync();  
            }
            throw new NotImplementedException("Randevu bulunamadı!");
        }

        public async Task<List<StafAppointmentDto>> ListStaffAppointment(int staffId, DateTime? date,int? filterType)
        {
            var staff = await _context.Staff.FindAsync(staffId);
            if (staff!= null && staff.Appointments!=null)
            {
                (DateTime start,DateTime end)=_timeService.GetWeekDay(date?? DateTime.UtcNow,filterType ?? 0);
                return await _context.Appointments.Where(x => x.StaffId == staffId && x.StartAt>=start&&x.EndAt<=end)
                    .Include(x=>x.Customer)
                    .Include(x=>x.Service)
                    .Include(x=>x.Business)
                    .Select(
                        x=> new StafAppointmentDto
                        {
                            StartAt=TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.StartAt,x.Business.TimeZone).ToString(),
                            EndAt=TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.EndAt,x.Business.TimeZone),
                            Customer=x.Customer.FullName,
                            Service=x.Service.Name,
                            CustomerNote=x.CustomerNotes,
                            Status=x.Status,
                            StaffColor=x.Staff.Color
                        }
                    ).ToListAsync();
                
            }
            throw new NotImplementedException("Randevu bulunamadı!");
        }
        public async Task<CustomerAppointmentDto> CustomerAppointmentResult(string url,Guid cancelToken)
        {
            var appoint= await _context.Appointments
                .Include(x=>x.Business)
                .Include(x=>x.Customer)
                .Include(x=>x.Service)
                .FirstOrDefaultAsync(x=>x.Business.Slug==url&&x.CancelToken==cancelToken);
            if(appoint!=null)
            {
                return new CustomerAppointmentDto
                {
                    StartAt=appoint.StartAt.ToString(),
                    EndAt=appoint.EndAt,
                    Service=appoint.Service.Name,
                    Customer=appoint.Customer.FullName,
                    Adress=appoint.Business.Address,
                    Status=appoint.Status


                };
            }
            throw new NotImplementedException("Randevu bulunamadı!");
        }

        
    }
}