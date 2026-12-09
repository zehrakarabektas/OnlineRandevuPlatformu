using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.CustomerDto;
using RandevuPlatformuAPI.Dto.EmailLogsDto;
using RandevuPlatformuAPI.Dto.PaginationDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Hubs;
using RandevuPlatformuAPI.Services.Availability;
using RandevuPlatformuAPI.Services.Interfaces;
using RandevuPlatformuAPI.Templates;

namespace RandevuPlatformuAPI.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApiContext _context;
        private readonly TimeService _timeService;
        private readonly IAvailabilityChains _appointmentChains;
        private readonly ICustomerService _customerService;
        private readonly IHubContext<SignalRHub> _hub;
        private readonly IEmailLogsService _emailLogsService;
        private readonly IDiscountService _discountService;

        public AppointmentService(ApiContext context, TimeService timeService, IAvailabilityChains appointmentChains, ICustomerService customerService, IHubContext<SignalRHub> hub, IEmailLogsService emailLogsService, IDiscountService discountService)
        {
            _context = context;
            _timeService = timeService;
            _appointmentChains = appointmentChains;
            _customerService = customerService;
            _hub = hub;
            _emailLogsService = emailLogsService;
            _discountService = discountService;
        }

        public async Task<AppointmentDetailDto> AppointmentDetail(int businessId,int appointId,int? userId)
        {
            var appoint = await _context.Appointments
                .Include(x=>x.Business)
                .Include(x => x.Customer)
                .Include(x => x.Service)
                .Include(x=>x.Staff)
                .WhereIf(userId.HasValue,x=>x.Staff.UserId==userId)
                .FirstOrDefaultAsync(x => x.Id == appointId && x.BusinessId==businessId);
            if (appoint == null)
            {
                throw new KeyNotFoundException("İşletmeye ait randevu bulunamadı!");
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
                StartAt = appoint.StartAt.ToLocal(appoint.Business.TimeZone),
                EndAt = appoint.EndAt.ToLocal(appoint.Business.TimeZone),
                Price = appoint.Price

            };

        }
        
        public async Task<PageResultDto<BusinessAppointmentDto>> BusinessAppoinment(int businessId, DateTime? datestart, DateTime? dateend, int? staffId, int? serviceId, appointmentStatus? status,int pageNumber)
        {
            var business = await _context.Businesses.FindAsync(businessId);
            if (business != null)
            {
                var start = datestart?.Date.ToUtc(business.TimeZone);
                var end = dateend?.Date.AddDays(1).ToUtc(business.TimeZone);

                var total= _context.Appointments.Count(x=>x.BusinessId==businessId);
                var appointments=await _context.Appointments.Where(x => x.BusinessId == businessId)
                    .Include(x => x.Customer)
                    .Include(x => x.Service)
                    .Include(x => x.Staff)
                    .WhereIf(start.HasValue, x => x.StartAt >= start)
                    .WhereIf(end.HasValue, x => x.StartAt < end)      // birini bos bırakırsa ona gore donebilecek sekilde eklemem lazım
                    .WhereIf(staffId.HasValue, x => x.StaffId == staffId)
                    .WhereIf(serviceId.HasValue, x => x.ServiceId == serviceId)
                    .WhereIf(status.HasValue, x => x.Status == status)
                    .OrderByDescending(x => x.StartAt)
                    .Skip((pageNumber - 1) * 20)
                    .Take(20)
                    .Select(
                        x => new BusinessAppointmentDto
                        {
                            Id=x.Id,
                            StartAt = x.StartAt.ToLocal(business.TimeZone),
                            EndAt=x.EndAt.ToLocal(business.TimeZone),
                            Customer = x.Customer.FullName,
                            Phone = x.Customer.Phone,
                            Service = x.Service.Name,
                            Source=x.Source,
                            StaffId=x.StaffId,
                            Staff = x.Staff.FullName,
                            StaffColor=x.Staff.Color,
                            Price = x.Price,
                            Status = x.Status

                        }
                    ).ToListAsync();
  

                    return new PageResultDto<BusinessAppointmentDto>(){
                        items = appointments,
                        totalItems=total,
                        pageNumber=pageNumber,
                        pageSize=20

                    };
                    
                }

            throw new KeyNotFoundException("Randevu bulunamadı!");
        }

        public async Task<List<TodayAppointmentDto>> TodayBusinessAppoinment(int businessId)
        {
            var business = await _context.Businesses.FindAsync(businessId);
            if (business != null)
            {
                (DateTime start, DateTime end) = _timeService.GetWeekDay(DateTime.UtcNow, 0, business.TimeZone);
                return await _context.Appointments.Where(x => x.BusinessId == businessId)
                    .Include(x => x.Customer)
                    .Include(x => x.Service)
                    .Include(x => x.Staff)
                    .Where(x => x.StartAt >=start && x.EndAt <= end) 
                    .OrderBy(x=>x.StartAt)
                    .Select(
                        x => new TodayAppointmentDto
                        {
                            StartAt = x.StartAt.ToLocal(business.TimeZone),
                            EndAt = x.EndAt.ToLocal(business.TimeZone),
                            Customer = x.Customer.FullName,
                            Phone = x.Customer.Phone,
                            Service = x.Service.Name,
                            Staff = x.Staff.FullName,
                            Status = x.Status
                        }
                    ).ToListAsync();
            }

            throw new KeyNotFoundException("Randevu bulunamadı!");
        }
        // TAMAMNALANMADI COUNT HESAPLAMALARI kontrol edilck
        public async Task<AppointmentSummaryDto> BusinessSummary(int businessid)
        {
            var business=await _context.Businesses.FindAsync(businessid);
            if(business==null)
            {
                throw new KeyNotFoundException("İşletme bulunamadı!");
            }
            var appoint = await _context.Appointments.Where(x => x.BusinessId == businessid).ToListAsync();
            var today= _timeService.GetWeekDay(DateTime.UtcNow, 0, business.TimeZone);
            var week= _timeService.GetWeekDay(DateTime.UtcNow,1,business.TimeZone);
            
            var todayTotal = appoint.Count(x => x.StartAt >= today.start && x.EndAt <= today.end);
            var weekTotal = appoint.Count(x => x.StartAt >= week.start && x.EndAt <= week.end);
            
            var revenueTotal = appoint.Where(x => x.StartAt >= week.start && x.EndAt <= week.end &&(x.Status==appointmentStatus.approved || x.Status==appointmentStatus.completed)).Sum(x => x.Price);
            var canceledTotal = appoint.Count(x => x.StartAt >= week.start && x.EndAt <= week.end && x.Status == appointmentStatus.cancelled);
        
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
                (DateTime start, DateTime end) = _timeService.GetWeekDay(date ?? DateTime.UtcNow, filterType ?? 0, business.TimeZone);
                return await _context.Appointments.Where(x => x.BusinessId == businessId && x.StartAt >= start && x.EndAt <= end)
                    .Include(x => x.Customer)
                    .Include(x => x.Service)
                    .Include(x => x.Staff)
                    .WhereIf(staffId.HasValue, x => x.StaffId == staffId)
                    .Where(x=>x.Status!=appointmentStatus.cancelled)
                    .Select(
                        x => new BusinessAppointmentDto
                        {
                            Id=x.Id,
                            StartAt = x.StartAt.ToLocal(business.TimeZone),
                            EndAt = x.EndAt.ToLocal(business.TimeZone),
                            Customer = x.Customer.FullName,
                            Phone=x.Customer.Phone,
                            Source=x.Source,
                            Service = x.Service.Name,
                            StaffId=x.StaffId,
                            Staff = x.Staff.FullName,
                            StaffColor = x.Staff.Color,
                            Price=x.Price,
                            Status =x.Status

                        }
                ).ToListAsync();
            }
            throw new KeyNotFoundException("Randevu bulunamadı!");
        }

        public async Task<List<StaffAppointmentDto>> ListStaffAppointment(int businessId,int userId, DateTime? date, int? filterType)
        {
            var staff = await _context.Staff.Include(x=>x.Business).FirstOrDefaultAsync(x=>x.UserId==userId && x.BusinessId==businessId);
            if (staff != null)
            {
                (DateTime start, DateTime end) = _timeService.GetWeekDay(date ?? DateTime.UtcNow, filterType ?? 0, staff.Business.TimeZone);
                return await _context.Appointments.Where(x => x.StaffId == staff.Id && x.StartAt >= start && x.EndAt <= end)
                    .Include(x => x.Customer)
                    .Include(x => x.Service)
                    .Include(x => x.Business)
                    .Select(
                        x => new StaffAppointmentDto
                        {
                            Id=x.Id,
                            StartAt = x.StartAt.ToLocal(x.Business.TimeZone),
                            EndAt = x.EndAt.ToLocal(x.Business.TimeZone),
                            Customer = x.Customer.FullName,
                            Service = x.Service.Name,
                            CustomerNote = x.CustomerNotes,
                            Status = x.Status,
                            StaffColor = x.Staff.Color
                        }
                    ).ToListAsync();

            }
            throw new KeyNotFoundException("Randevu bulunamadı!");
        }
        public async Task<CustomerAppointmentResultDto> CustomerAppointmentResult(string url, Guid cancelToken)
        {
            var appoint = await _context.Appointments
                .Include(x => x.Business)
                .Include(x => x.Customer)
                .Include(x => x.Service)
                .Include(x => x.Staff)
                .FirstOrDefaultAsync(x => x.Business.Slug == url && x.CancelToken == cancelToken);
            if (appoint != null)
            {
                return new CustomerAppointmentResultDto
                {
                    Busines=appoint.Business.Name,
                    StartAt = appoint.StartAt.ToLocal(appoint.Business.TimeZone),
                    EndAt = appoint.EndAt.ToLocal(appoint.Business.TimeZone),
                    Service = appoint.Service.Name,
                    Price =appoint.Price,
                    Minutes=appoint.Service.DurationMinutes,
                    Staff=appoint.Staff.FullName,
                    CustomerEmail = appoint.Customer.Email,
                    Adress = appoint.Business.Address,
                    Status = appoint.Status,
                    LastCanceledDate=appoint.StartAt.AddHours(-appoint.Business.CancelLimitHours).ToLocal(appoint.Business.TimeZone),

                };
            }
            throw new KeyNotFoundException("Randevu bulunamadı!");
        }
        public async Task<AvailabilityResult> CreateAppointment(int businessId, CreateAppointmentDto createAppointmentDto)
        {
            var business= await _context.Businesses.Where(x=>x.Id==businessId&& x.IsActive).AnyAsync();
            if(createAppointmentDto==null || business==false)
            {
                throw new KeyNotFoundException("Oluşturulcak randevu bulunamadı.");
            }
            var reserve= await _context.StaffServices.Where(x=>x.StaffId==createAppointmentDto.StaffId
                    &&x.ServiceId == createAppointmentDto.ServiceId 
                    &&x.Staff.BusinessId == businessId && x.Staff.IsActive 
                    &&x.Services.BusinessId == businessId && x.Services.IsActive)
                    .Select(x => new
                    {
                        StaffId=x.StaffId,
                        ServiceId= x.ServiceId,
                        DurationMinutes= x.Services.DurationMinutes,   
                        BufferMinutes= x.Services.BufferMinutes,     
                        Price = x.Price  ??  x.Services.Price,
                        TimeZone = x.Staff.Business.TimeZone ?? "Europe/Istanbul"
                    }).FirstOrDefaultAsync();

            if (reserve == null)
            {
                throw new KeyNotFoundException("Seçilen çalışan bu hizmeti veremiyor ya da aktif değil.");
            }
            var startUtc =createAppointmentDto.StartAt.ToUtc(reserve.TimeZone);

            var availability= new AvailabilityContext
            {
                BusinessId=businessId,
                StaffId=reserve.StaffId,
                StartAt=startUtc,
                EndAt = startUtc.AddMinutes(reserve.DurationMinutes + reserve.BufferMinutes),
                TimeZone=reserve.TimeZone,
                
            };
            using var transaction= await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var result = await _appointmentChains.AppointmentAsync(availability);
                if (!result.IsSuccess)
                {
                    return result;
                }
                createAppointmentDto.Phone = new string(createAppointmentDto.Phone.Where(char.IsDigit).ToArray());
                var customerId = await _customerService.IsBusinessCustomer(businessId, createAppointmentDto.Phone);
    
                var appointment= new Appointment
                {
                    BusinessId=businessId,
                    StaffId=reserve.StaffId,
                    ServiceId=reserve.ServiceId,
                    StartAt=availability.StartAt,
                    EndAt=availability.EndAt,
                    Status=appointmentStatus.approved,
                    Source=createAppointmentDto.Source,
                    Price= reserve.Price,
                    CustomerNotes=createAppointmentDto.CustomerNote
                };
                _context.Add(appointment);
                if (customerId.HasValue)
                {
                    appointment.Customer = await _context.Customers.FindAsync(customerId.Value)?? throw new KeyNotFoundException("Müşteri bulunamadı.");
                    if (!string.IsNullOrWhiteSpace(createAppointmentDto.Email))
                        appointment.Customer!.Email = createAppointmentDto.Email;
                   
                }
                else
                {
                    appointment.Customer = new Customer
                    {
                        BusinessId = businessId,
                        FullName = new CultureInfo("tr-TR").TextInfo.ToTitleCase(createAppointmentDto.CustomerName.Trim().ToLower()),
                        Phone = createAppointmentDto.Phone,
                        Email=createAppointmentDto.Email
                    };
                }
                //maillog gelcek 
                if (appointment.Customer.Email != null)
                {
                    var approvedMailLog= new CreateEmailLogsDto
                    {
                        Appointment=appointment,
                        Type= EmailLogType.approved,
                        ToEmail=appointment.Customer.Email,
                        ScheduleAt=DateTime.UtcNow,
                    };
                    var remindingMailLog= new CreateEmailLogsDto
                    {
                        Appointment=appointment,
                        Type= EmailLogType.reminding,
                        ToEmail=appointment.Customer.Email,
                        ScheduleAt=appointment.StartAt.AddHours(-24),
                    };
                   
                    await _emailLogsService.CreateEmailLogs(approvedMailLog);
                    await _emailLogsService.CreateEmailLogs(remindingMailLog); 
                }
                 
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                await _hub.Clients.Group($"business-{businessId}").SendAsync("SummaryChanged");
                await _hub.Clients.Group($"staff-{appointment.StaffId}").SendAsync("MyAppointmentsChanged");
                result.CancelToken=appointment.CancelToken;
                return result;
            }
            catch (Exception ex) when (ex.GetBaseException() is SqlException { Number: 1205 })
            {
                return AvailabilityResult.Fail("APPOINTMENT_CONFLICT", "Bu saat az önce doldu. Lütfen başka bir saat seçin.");
            }
        }

        public Task DeleteAppointment(int businessId, int appointmentId)
        {
            throw new NotImplementedException();
        }
        public async Task CanceledBusinessAppointment(int businessId, int appointmentId)
        {
            var appointment= await _context.Appointments.Include(x=>x.Business).Include(x=>x.Customer).Where(x=>x.BusinessId==businessId&& x.Id==appointmentId).FirstOrDefaultAsync();
            if (appointment == null)
                throw new KeyNotFoundException("Randevu bulunamadı.");

            else if (appointment.Status == appointmentStatus.cancelled)
                return;                                                

            else if (appointment.Status != appointmentStatus.approved)
                throw new InvalidOperationException("Sadece onaylı randevular iptal edilebilir.");

            else if (appointment.StartAt <= DateTime.UtcNow.AddHours(appointment.Business.CancelLimitHours))
                throw new InvalidOperationException($"Randevuya {appointment.Business.CancelLimitHours} saatten az kaldığı için iptal edilemez.");
            appointment.Status= appointmentStatus.cancelled;
            appointment.CancelledAt=DateTime.UtcNow;
            //MAİLLOG GELCEK MAİL ATILCAK
            await _emailLogsService.UpdateStatusEmailLogs(appointment.Id);
            var createMailLog= new CreateEmailLogsDto
            {
                Appointment=appointment,
                Type= EmailLogType.cancelled,
                ToEmail=appointment.Customer.Email,
                ScheduleAt=DateTime.UtcNow
            };
            await _emailLogsService.CreateEmailLogs(createMailLog);
            await _context.SaveChangesAsync();

            
        }
        public async Task CanceledCustomerAppointment(string slug,Guid CancelToken)
        {
            var appointment= await _context.Appointments.Include(x=>x.Business).Include(x=>x.Customer).Where(x=> x.CancelToken==CancelToken && x.Business.Slug==slug).FirstOrDefaultAsync();
            if (appointment == null||CancelToken == Guid.Empty || appointment.Business.Slug==null)
                throw new KeyNotFoundException("Randevu bulunamadı.");

            if (appointment.Status == appointmentStatus.cancelled)
                return;                                                   

            else if (appointment.Status != appointmentStatus.approved)
                throw new InvalidOperationException("Sadece onaylı randevular iptal edilebilir.");

            else if (appointment.StartAt <= DateTime.UtcNow)
                throw new InvalidOperationException("Saati geçmiş bir randevu iptal edilemez.");

            else if (appointment.StartAt < DateTime.UtcNow.AddHours(appointment.Business.CancelLimitHours))
                throw new InvalidOperationException($"Randevuya {appointment.Business.CancelLimitHours} saatten az kaldığı için iptal edilemez.");
            appointment.Status= appointmentStatus.cancelled;
            appointment.CancelledAt=DateTime.UtcNow;
            //MAİLLOG GELCEK MAİL ATILCAK
            //var (subject,body)=MailTemplates.AppointmentCanceled(appointment.Business.Name,appointment.CancelToken.ToString());
            await _emailLogsService.UpdateStatusEmailLogs(appointment.Id);
            var createMailLog= new CreateEmailLogsDto
            {
                Appointment=appointment,
                Type= EmailLogType.cancelled,
                ToEmail=appointment.Customer.Email,
                ScheduleAt=DateTime.UtcNow
            };
            await _emailLogsService.CreateEmailLogs(createMailLog);
            await _context.SaveChangesAsync();

        }

        public async Task UpdateStatusAppointment(int businessId, int appointmentId, appointmentStatus status)
        {
            if (!(status == appointmentStatus.completed || status == appointmentStatus.notComing))
                throw new InvalidOperationException("Geçersiz durum değeri.");
                
            var appointment= await _context.Appointments.Where(x=>x.BusinessId==businessId && x.Id==appointmentId).FirstOrDefaultAsync();
            if (appointment == null)
            {
                throw new KeyNotFoundException("Randevu bulunamadı.");
            }
            if (appointment.Status == status)
                return;
            if(appointment.Status!= appointmentStatus.approved)
                throw new InvalidOperationException("Bu randevunun durumu güncellenemez.");
            
            if (appointment.StartAt > DateTime.UtcNow)
                throw new InvalidOperationException("Saati gelmemiş bir randevu işaretlenemez.");

            appointment.Status=status;
            await _context.SaveChangesAsync();
            
        }

        public async Task<AvailabilityResult> CreateAppointment3(int businessId, CreateAppointmentDto createAppointmentDto)
        {
            var business= await _context.Businesses.Where(x=>x.Id==businessId&& x.IsActive).AnyAsync();
            if(createAppointmentDto==null || business==false)
            {
                throw new KeyNotFoundException("Oluşturulcak randevu bulunamadı.");
            }
            var reserveList= await _context.StaffServices
                    .WhereIf(createAppointmentDto.StaffId>0,x=>x.StaffId==createAppointmentDto.StaffId)
                    .Where(x=>x.ServiceId == createAppointmentDto.ServiceId 
                            &&x.Staff.BusinessId == businessId && x.Staff.IsActive 
                            &&x.Services.BusinessId == businessId && x.Services.IsActive)
                    .Select(x => new
                    {
                        StaffId=x.StaffId,
                        ServiceId= x.ServiceId,
                        DurationMinutes= x.Services.DurationMinutes,   
                        BufferMinutes= x.Services.BufferMinutes,     
                        Price = x.Price  ??  x.Services.Price,
                        TimeZone = x.Staff.Business.TimeZone ?? "Europe/Istanbul"
                    }).ToListAsync();
            if (!reserveList.Any())
            {
                throw new KeyNotFoundException("Seçilen çalışan bu hizmeti veremiyor ya da aktif değil.");
            }
            if (createAppointmentDto.StaffId <= 0 && reserveList.Count > 1)
                reserveList = reserveList.OrderBy(_ => Random.Shared.Next()).ToList();

            var reserve=reserveList[0];
            var startUtc =createAppointmentDto.StartAt.ToUtc(reserve.TimeZone);

            var availability= new AvailabilityContext
            {
                BusinessId=businessId,
                StaffId=reserve.StaffId,
                StartAt=startUtc,
                EndAt = startUtc.AddMinutes(reserve.DurationMinutes + reserve.BufferMinutes),
                TimeZone=reserve.TimeZone,
                
            };
            createAppointmentDto.Phone = new string(createAppointmentDto.Phone.Where(char.IsDigit).ToArray());
            var customerId = await _customerService.IsBusinessCustomer(businessId, createAppointmentDto.Phone);
    
            //burası yanlıs duzeltilcek
            using var transaction= await _context.Database.BeginTransactionAsync();
            try
            {
                var result = AvailabilityResult.Fail("TimeSlot","Bu saat bulunmamakta.");
                
                foreach(var r in reserveList)
                {
                    availability.StaffId=r.StaffId;
                    await _context.Staff.FromSqlInterpolated($"Select * from Staff with (UPDLOCK,HOLDLOCK) Where Id={availability.StaffId}").FirstAsync();
                    var control=await _appointmentChains.AppointmentAsync(availability);
                    if (control.IsSuccess)
                    {
                        reserve=r;
                        result=control;
                        break;
                    }
                }
                if (!result.IsSuccess)
                {
                    return result;
                }
                
                var appointment= new Appointment
                {
                    BusinessId=businessId,
                    StaffId=reserve.StaffId,
                    ServiceId=reserve.ServiceId,
                    StartAt=availability.StartAt,
                    EndAt=availability.EndAt,
                    Status=appointmentStatus.approved,
                    Source=createAppointmentDto.Source,
                    Price= reserve.Price,
                    CustomerNotes=createAppointmentDto.CustomerNote
                };
                _context.Add(appointment);
                if (customerId.HasValue)
                {
                    appointment.Customer = await _context.Customers.FindAsync(customerId.Value)?? throw new KeyNotFoundException("Müşteri bulunamadı.");
                    if (!string.IsNullOrWhiteSpace(createAppointmentDto.Email))
                        appointment.Customer!.Email = createAppointmentDto.Email;
                   
                }
                else
                {
                    appointment.Customer = new Customer
                    {
                        BusinessId = businessId,
                        FullName = new CultureInfo("tr-TR").TextInfo.ToTitleCase(createAppointmentDto.CustomerName.Trim().ToLower()),
                        Phone = createAppointmentDto.Phone,
                        Email=createAppointmentDto.Email
                    };
                }
              
                //maillog gelcek 
               if (appointment.Customer.Email != null)
                {
                    var approvedMailLog= new CreateEmailLogsDto
                    {
                        Appointment=appointment,
                        Type= EmailLogType.approved,
                        ToEmail=appointment.Customer.Email,
                        ScheduleAt=DateTime.UtcNow,
                    };
                    var remindingMailLog= new CreateEmailLogsDto
                    {
                        Appointment=appointment,
                        Type= EmailLogType.reminding,
                        ToEmail=appointment.Customer.Email,
                        ScheduleAt=appointment.StartAt.AddHours(-24),
                    };
                   
                    await _emailLogsService.CreateEmailLogs(approvedMailLog);
                    await _emailLogsService.CreateEmailLogs(remindingMailLog); 
                }
                
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                await _hub.Clients.Group($"business-{businessId}").SendAsync("SummaryChanged");
                await _hub.Clients.Group($"staff-{appointment.StaffId}").SendAsync("MyAppointmentsChanged");
                result.CancelToken=appointment.CancelToken;

                return result;
            }
            catch (Exception ex) when (ex.GetBaseException() is SqlException { Number: 1205 })
            {
                return AvailabilityResult.Fail("APPOINTMENT_CONFLICT", "Bu saat az önce doldu. Lütfen başka bir saat seçin.");
            }
        }
        public async Task<AvailabilityResult> CreateAppointment2(int businessId, CreateAppointmentDto createAppointmentDto)
        {
            var business = await _context.Businesses.Where(x => x.Id == businessId && x.IsActive).AnyAsync();
            if (createAppointmentDto == null || business == false)
            {
                throw new KeyNotFoundException("Oluşturulcak randevu bulunamadı.");
            }
        
            var reserveList = await _context.StaffServices
                    .WhereIf(createAppointmentDto.StaffId > 0, x => x.StaffId == createAppointmentDto.StaffId)
                    .Where(x => x.ServiceId == createAppointmentDto.ServiceId
                            && x.Staff.BusinessId == businessId && x.Staff.IsActive
                            && x.Services.BusinessId == businessId && x.Services.IsActive)
                    .Select(x => new
                    {
                        StaffId = x.StaffId,
                        ServiceId = x.ServiceId,
                        DurationMinutes = x.Services.DurationMinutes,
                        BufferMinutes = x.Services.BufferMinutes,
                        Price = x.Price ?? x.Services.Price,
                        TimeZone = x.Staff.Business.TimeZone ?? "Europe/Istanbul"
                    }).ToListAsync();
        
            if (!reserveList.Any())
            {
                throw new KeyNotFoundException("Seçilen çalışan bu hizmeti veremiyor ya da aktif değil.");
            }
            if (createAppointmentDto.StaffId <= 0 && reserveList.Count > 1)
                reserveList = reserveList.OrderBy(_ => Random.Shared.Next()).ToList();
        
            var reserve = reserveList[0];
            var startUtc = createAppointmentDto.StartAt.ToUtc(reserve.TimeZone);
        
            var availability = new AvailabilityContext
            {
                BusinessId = businessId,
                StaffId = reserve.StaffId,
                StartAt = startUtc,
                EndAt = startUtc.AddMinutes(reserve.DurationMinutes + reserve.BufferMinutes),
                TimeZone = reserve.TimeZone,
            };
            createAppointmentDto.Phone = new string(createAppointmentDto.Phone?.Where(char.IsDigit).ToArray());
            var customerId = await _customerService.IsBusinessCustomer(businessId, createAppointmentDto.Phone);
        
            Customer? existingCustomer = null;
            if (customerId.HasValue)
                existingCustomer = await _context.Customers.FindAsync(customerId.Value)
                    ?? throw new KeyNotFoundException("Müşteri bulunamadı.");
        
            
            var activeDiscounts = await _discountService.GetActiveDiscountsAsync(businessId);
            var percent = _discountService.CalculatePercent(activeDiscounts, createAppointmentDto.ServiceId);
        
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var result = AvailabilityResult.Fail("TimeSlot", "Bu saat bulunmamakta.");
        
                foreach (var r in reserveList)
                {
                    availability.StaffId = r.StaffId;
                    await _context.Staff.FromSqlInterpolated($"Select * from Staff with (UPDLOCK,HOLDLOCK) Where Id={availability.StaffId}").FirstAsync();
                    var control = await _appointmentChains.AppointmentAsync(availability);
                    if (control.IsSuccess)
                    {
                        reserve = r;
                        result = control;
                        break;
                    }
                }
                if (!result.IsSuccess)
                {
                    return result;
                }
        
                var appointment = new Appointment
                {
                    BusinessId = businessId,
                    StaffId = reserve.StaffId,
                    ServiceId = reserve.ServiceId,
                    StartAt = availability.StartAt,
                    EndAt = availability.EndAt,
                    Status = appointmentStatus.approved,
                    Source = createAppointmentDto.Source,
                    Price = Math.Round(reserve.Price * (100 - percent) / 100m, 2),
                    CustomerNotes = createAppointmentDto.CustomerNote
                };
                _context.Add(appointment);
        
                if (existingCustomer != null)
                {
                    appointment.Customer = existingCustomer;
                    if (!string.IsNullOrWhiteSpace(createAppointmentDto.Email))
                        appointment.Customer.Email = createAppointmentDto.Email;
                }
                else
                {
                    appointment.Customer = new Customer
                    {
                        BusinessId = businessId,
                        FullName = new CultureInfo("tr-TR").TextInfo.ToTitleCase(createAppointmentDto.CustomerName.Trim().ToLower()),
                        Phone = createAppointmentDto.Phone,
                        Email = createAppointmentDto.Email
                    };
                }
        
                if (!string.IsNullOrWhiteSpace(appointment.Customer.Email))
                {
                    var approvedMailLog = new CreateEmailLogsDto
                    {
                        Appointment = appointment,
                        Type = EmailLogType.approved,
                        ToEmail = appointment.Customer.Email,
                        ScheduleAt = DateTime.UtcNow,
                    };
                    var remindingMailLog = new CreateEmailLogsDto
                    {
                        Appointment = appointment,
                        Type = EmailLogType.reminding,
                        ToEmail = appointment.Customer.Email,
                        ScheduleAt = appointment.StartAt.AddHours(-24),
                    };
        
                    await _emailLogsService.CreateEmailLogs(approvedMailLog);
                    if (remindingMailLog.ScheduleAt > DateTime.UtcNow)
                        await _emailLogsService.CreateEmailLogs(remindingMailLog);
                }
        
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                await _hub.Clients.Group($"business-{businessId}").SendAsync("SummaryChanged");
                await _hub.Clients.Group($"staff-{appointment.StaffId}").SendAsync("CreateAppointment");
                result.CancelToken = appointment.CancelToken;
                return result;
            }
            catch (Exception ex) when (ex.GetBaseException() is SqlException { Number: 1205 })
            {
                return AvailabilityResult.Fail("APPOINTMENT_CONFLICT", "Bu saat az önce doldu. Lütfen başka bir saat seçin.");
            }
        }
    }
}