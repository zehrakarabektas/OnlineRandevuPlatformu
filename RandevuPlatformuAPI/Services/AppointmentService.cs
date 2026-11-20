using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.CustomerDto;
using RandevuPlatformuAPI.Dto.ServicesDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Availability;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApiContext _context;
        private readonly TimeService _timeService;
        private readonly IAvailabilityChains _appointmentChains;

        public AppointmentService(ApiContext context, TimeService timeService, IAvailabilityChains appointmentChains)
        {
            _context = context;
            _timeService = timeService;
            _appointmentChains = appointmentChains;
        }

        public async Task<AppointmentDetailDto> AppointmentDetail(int businessId,int appointId)
        {
            var appoint = await _context.Appointments
                .Include(x => x.Customer)
                .Include(x => x.Service)
                .Include(x=>x.Staff)
                .FirstOrDefaultAsync(x => x.Id == appointId && x.BusinessId==businessId);
            if (appoint == null)
            {
                throw new NotImplementedException("İşletmeye ait randevu bulunamadı!");
            }
            return new AppointmentDetailDto
            {
                Id = appoint.Id,
                CustomerInfo = new CustomerInfoDto
                {
                    CustomerId = appoint.Customer.Id,
                    FullName = appoint.Customer.FullName,
                    Notes = appoint.Customer.Notes,
                    Phone = appoint.Customer.Phone,
                    Email = appoint.Customer.Email
                },
                ServiceInfo = appoint.Service.Name,
                Staff=appoint.Staff.FullName,
                StaffColor= appoint.Staff.Color,
                CustomerNote = appoint.CustomerNotes,
                Status = appoint.Status,
                StartAt = appoint.StartAt,
                EndAt = appoint.EndAt,
                Price = appoint.Price

            };

        }
        
        public async Task<List<BusinessAppointmentDto>> BusinessAppoinment(int businessId, DateTime? datestart, DateTime? dateend, int? staffId, int? serviceId, appointmentStatus? status)
        {
            var business = await _context.Businesses.FindAsync(businessId);
            if (business != null)
            {
                (DateTime start, DateTime end) = _timeService.GetWeekDay(datestart ?? DateTime.UtcNow, 0);
                return await _context.Appointments.Where(x => x.BusinessId == businessId)
                    .Include(x => x.Customer)
                    .Include(x => x.Service)
                    .Include(x => x.Staff)
                    .WhereIf(datestart.HasValue && dateend.HasValue, x => x.StartAt >= datestart && x.EndAt <= dateend) // birini bos bırakırsa ona gore donebilecek sekilde eklemem lazım
                    .WhereIf(staffId.HasValue, x => x.StaffId == staffId)
                    .WhereIf(serviceId.HasValue, x => x.ServiceId == serviceId)
                    .WhereIf(status.HasValue, x => x.Status == status)
                    .Select(
                        x => new BusinessAppointmentDto
                        {
                            Id=x.Id,
                            StartAt = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.StartAt, business.TimeZone),
                            EndAt=TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.EndAt, business.TimeZone),
                            Customer = x.Customer.FullName,
                            Phone = x.Customer.Phone,
                            Service = x.Service.Name,
                            StaffId=x.StaffId,
                            Staff = x.Staff.FullName,
                            StaffColor=x.Staff.Color,
                            Price = x.Price,
                            Status = x.Status

                        }
                    ).ToListAsync();
            }

            throw new NotImplementedException("Randevu bulunamadı!");
        }
        public async Task<List<TodayAppointmentDto>> TodayBusinessAppoinment(int businessId)
        {
            var business = await _context.Businesses.FindAsync(businessId);
            if (business != null)
            {
                (DateTime start, DateTime end) = _timeService.GetWeekDay(DateTime.UtcNow, 0);
                return await _context.Appointments.Where(x => x.BusinessId == businessId)
                    .Include(x => x.Customer)
                    .Include(x => x.Service)
                    .Include(x => x.Staff)
                    .Where(x => x.StartAt >=start && x.EndAt <= end) 
                    .OrderBy(x=>x.StartAt)
                    .Select(
                        x => new TodayAppointmentDto
                        {
                            StartAt = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.StartAt, business.TimeZone),
                            EndAt = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.EndAt, business.TimeZone),
                            Customer = x.Customer.FullName,
                            Phone = x.Customer.Phone,
                            Service = x.Service.Name,
                            Staff = x.Staff.FullName,
                            Status = x.Status
                        }
                    ).ToListAsync();
            }

            throw new NotImplementedException("Randevu bulunamadı!");
        }
        // TAMAMNALANMADI COUNT HESAPLAMALARI kontrol edilck
        public async Task<AppointmentSummaryDto> BusinessSummary(int businessid)
        {
            var business=await _context.Businesses.FindAsync(businessid);
            if(business==null)
            {
                throw new NotImplementedException("İşletme bulunamadı!");
            }
            var appoint = await _context.Appointments.Where(x => x.BusinessId == businessid).ToListAsync();
            var today= _timeService.GetWeekDay(TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.Now, business.TimeZone),0);
            var week= _timeService.GetWeekDay(TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.Now, business.TimeZone),1);
           
            var todayTotal = appoint.Count(x => x.StartAt >= today.start && x.EndAt <= today.end);
            var weekTotal = appoint.Count(x => x.StartAt >= week.start && x.EndAt <= week.end);
            
            var revenueTotal = appoint.Where(x => x.StartAt >= week.start && x.EndAt <= week.end &&(x.Status==appointmentStatus.approved || x.Status==appointmentStatus.completed)).Sum(x => x.Price);
            var canceledTotal = appoint.Count(x => x.StartAt >= week.start && x.EndAt <= week.end && x.Status == appointmentStatus.cancelled);
             // --- GEÇİCİ DEBUG ---
            Console.WriteLine($"--- SINIRLAR ---");
            Console.WriteLine($"Bugün: {today.start:yyyy-MM-dd HH:mm:ss} ({today.start.Kind})  ->  {today.end:yyyy-MM-dd HH:mm:ss} ({today.end.Kind})");
            Console.WriteLine($"Hafta: {week.start:yyyy-MM-dd HH:mm:ss} ({week.start.Kind})  ->  {week.end:yyyy-MM-dd HH:mm:ss} ({week.end.Kind})");

            Console.WriteLine($"--- HEPSİ ({appoint.Count}) ---");
            foreach (var a in appoint)
            {
                var inToday = a.StartAt >= today.start && a.EndAt <= today.end;
                var inWeek = a.StartAt >= week.start && a.EndAt <= week.end;
                Console.WriteLine($"#{a.Id}  {a.StartAt:yyyy-MM-dd HH:mm} -> {a.EndAt:yyyy-MM-dd HH:mm} ({a.StartAt.Kind})  {a.Status}  bugün:{(inToday ? "EVET" : "hayır")}  hafta:{(inWeek ? "EVET" : "hayır")}");
            }
            Console.WriteLine($"--- SONUÇ ---  bugün:{todayTotal}  hafta:{weekTotal}  iptal:{canceledTotal}");
            // --- GEÇİCİ DEBUG SONU ---
            return new AppointmentSummaryDto
            {
                TimeZoneInfo= business.TimeZone,
                TodayAppointmentTotal = todayTotal,
                WeekAppointmentTotal = weekTotal,
                EstimatedRenevue = revenueTotal,
                WeekCanceledAppointmentTotal = canceledTotal
            };
        }

        public async Task<List<BusinessAppointmentDto>> ListBusinessAppointment(int businessId, DateTime? date, int? filterType, int? staffId)
        {
            var business = await _context.Businesses.FindAsync(businessId);
            if (business != null)
            {
                (DateTime start, DateTime end) = _timeService.GetWeekDay(date ?? DateTime.UtcNow, filterType ?? 0);
                return await _context.Appointments.Where(x => x.BusinessId == businessId && x.StartAt >= start && x.EndAt <= end)
                    .Include(x => x.Customer)
                    .Include(x => x.Service)
                    .Include(x => x.Staff)
                    .WhereIf(staffId.HasValue, x => x.StaffId == staffId)
                    .Select(
                        x => new BusinessAppointmentDto
                        {
                            Id=x.Id,
                            StartAt = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.StartAt, business.TimeZone),
                            EndAt = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.EndAt, business.TimeZone),
                            Customer = x.Customer.FullName,
                            Phone=x.Customer.Phone,
                            Service = x.Service.Name,
                            StaffId=x.StaffId,
                            Staff = x.Staff.FullName,
                            StaffColor = x.Staff.Color,
                            Price=x.Price,
                            Status =x.Status

                        }
                ).ToListAsync();
            }
            throw new NotImplementedException("Randevu bulunamadı!");
        }

        public async Task<List<StafAppointmentDto>> ListStaffAppointment(int userId, DateTime? date, int? filterType)
        {
            var staff = await _context.Staff.FirstOrDefaultAsync(x=>x.UserId==userId);
            if (staff != null && staff.Appointments != null)
            {
                (DateTime start, DateTime end) = _timeService.GetWeekDay(date ?? DateTime.UtcNow, filterType ?? 0);
                return await _context.Appointments.Where(x => x.StaffId == staff.Id && x.StartAt >= start && x.EndAt <= end)
                    .Include(x => x.Customer)
                    .Include(x => x.Service)
                    .Include(x => x.Business)
                    .Select(
                        x => new StafAppointmentDto
                        {
                            StartAt = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.StartAt, x.Business.TimeZone),
                            EndAt = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(x.EndAt, x.Business.TimeZone),
                            Customer = x.Customer.FullName,
                            Service = x.Service.Name,
                            CustomerNote = x.CustomerNotes,
                            Status = x.Status,
                            StaffColor = x.Staff.Color
                        }
                    ).ToListAsync();

            }
            throw new NotImplementedException("Randevu bulunamadı!");
        }
        public async Task<CustomerAppointmentDto> CustomerAppointmentResult(string url, Guid cancelToken)
        {
            var appoint = await _context.Appointments
                .Include(x => x.Business)
                .Include(x => x.Customer)
                .Include(x => x.Service)
                .FirstOrDefaultAsync(x => x.Business.Slug == url && x.CancelToken == cancelToken);
            if (appoint != null)
            {
                return new CustomerAppointmentDto
                {
                    StartAt = appoint.StartAt,
                    EndAt = appoint.EndAt,
                    Service = appoint.Service.Name,
                    Customer = appoint.Customer.FullName,
                    Adress = appoint.Business.Address,
                    Status = appoint.Status


                };
            }
            throw new NotImplementedException("Randevu bulunamadı!");
        }

        public async Task<AvailabilityResult> CreateAppointment(int businessId, CreateAppointmentDto createAppointmentDto)
        {
            var business= await _context.Businesses.Where(x=>x.Id==businessId&& x.IsActive).AnyAsync();
            if(createAppointmentDto==null || business==false)
            {
                throw new NotImplementedException("Oluşturulcak randevu bulunamadı.");
            }
            var reserve= await _context.StaffServices.Where(x=>x.StaffId==createAppointmentDto.StaffId
                    &&x.StaffId == createAppointmentDto.StaffId 
                    &&x.ServiceId == createAppointmentDto.ServiceId 
                    &&x.Staff.BusinessId == businessId && x.Staff.IsActive 
                    &&x.Services.BusinessId == businessId && x.Services.IsActive)
                    .Select(x => new
                    {
                        StaffId=x.StaffId,
                        ServiceId = x.ServiceId,
                        DurationMinutes = x.Services.DurationMinutes,   // hizmet süresi
                        BufferMinutes   = x.Services.BufferMinutes,     // hazırlık süresi (işletmedeyse: x.Staff.Business.BufferMinutes)
                        TimeZone        = x.Staff.Business.TimeZone ?? "Europe/Istanbul"
                    }).FirstOrDefaultAsync();

            if (reserve == null)
            {
                throw new KeyNotFoundException("Seçilen çalışan bu hizmeti veremiyor ya da aktif değil.");
            }
            var availability= new AvailabilityContext
            {
                BusinessId=businessId,
                StaffId=reserve.StaffId,
                StartAt=createAppointmentDto.StartAT,
                EndAt = createAppointmentDto.StartAT.AddMinutes(reserve.DurationMinutes + reserve.BufferMinutes),
                TimeZone=reserve.TimeZone,
                
            };
            var result = await _appointmentChains.AppointmentAsync(availability);
            if (!result.IsSuccess)
            {
                return result;
            }
            var appointment= new Appointment
            {
                BusinessId=businessId,
                StaffId=reserve.StaffId,
                ServiceId=reserve.ServiceId,
                //CustomerId=reserve.CustomerId,  //customer yeni de olusabilir.
                StartAt=availability.StartAt,
                EndAt=availability.EndAt,
                Status=appointmentStatus.approved
            };
            await _context.AddAsync(appointment);
            await _context.SaveChangesAsync();
            return result;
            
        }

        public Task DeleteAppointment(int businessId, int appointmentId)
        {
            throw new NotImplementedException();
        }
        public async Task CanceledBusinessAppointment(int businessId, int appointmentId)
        {
            var appointment= await _context.Appointments.Include(x=>x.Business).Where(x=>x.BusinessId==businessId&& x.Id==appointmentId).FirstOrDefaultAsync();
            if (appointment == null)
                throw new KeyNotFoundException("Randevu bulunamadı.");

            if (appointment.Status == appointmentStatus.cancelled)
                return;                                                

            if (appointment.Status != appointmentStatus.approved)
                throw new InvalidOperationException("Sadece onaylı randevular iptal edilebilir.");

            if (appointment.StartAt <= DateTime.UtcNow)
                throw new InvalidOperationException("Saati geçmiş bir randevu iptal edilemez.");
            appointment.Status= appointmentStatus.cancelled;
            //MAİLLOG GELCEK MAİL ATILCAK
            await _context.SaveChangesAsync();

            
        }
        public async Task CanceledCustomerAppointment(string slug,Guid CancelToken)
        {
            var appointment= await _context.Appointments.Include(x=>x.Business).Where(x=> x.CancelToken==CancelToken && x.Business.Slug==slug).FirstOrDefaultAsync();
            if (appointment == null||CancelToken == Guid.Empty || appointment.Business.Slug==null)
                throw new KeyNotFoundException("Randevu bulunamadı.");

            if (appointment.Status == appointmentStatus.cancelled)
                return;                                                   // zaten iptal, bir şey yapma

            if (appointment.Status != appointmentStatus.approved)
                throw new InvalidOperationException("Sadece onaylı randevular iptal edilebilir.");

            if (appointment.StartAt <= DateTime.UtcNow)
                throw new InvalidOperationException("Saati geçmiş bir randevu iptal edilemez.");

            if (appointment.StartAt < DateTime.UtcNow.AddHours(appointment.Business.CancelLimitHours))
                throw new InvalidOperationException($"Randevuya {appointment.Business.CancelLimitHours} saatten az kaldığı için iptal edilemez.");
            appointment.Status= appointmentStatus.cancelled;
            //MAİLLOG GELCEK MAİL ATILCAK
            await _context.SaveChangesAsync();

        }

        public async Task UpdateStatusAppointment(int businessId, int appointmentId, appointmentStatus appointmentStatus)
        {
            if(appointmentStatus!= appointmentStatus.approved || appointmentStatus!=appointmentStatus.notComing)
            {
                throw new InvalidOperationException("Bu randevunun durumu güncellenemez.");
            }
            var appointment= await _context.Appointments.Where(x=>x.BusinessId==businessId && x.Id==appointmentId).FirstOrDefaultAsync();
            if (appointment == null)
            {
                throw new KeyNotFoundException("Randevu bulunamadı.");
            }
            if (appointment.Status == appointmentStatus)
                return;
            if(appointment.Status!= appointmentStatus.approved)
                throw new InvalidOperationException("Bu randevunun durumu güncellenemez.");
            
            if (appointment.StartAt > DateTime.UtcNow)
                throw new InvalidOperationException("Saati gelmemiş bir randevu işaretlenemez.");

            appointment.Status=appointmentStatus;
            await _context.SaveChangesAsync();
            
        }
    }
}