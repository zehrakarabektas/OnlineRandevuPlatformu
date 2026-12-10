using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.ServicesDto;
using RandevuPlatformuAPI.Dto.StaffDto;
using RandevuPlatformuAPI.Dto.TimeOffsDto;
using RandevuPlatformuAPI.Dto.Users;
using RandevuPlatformuAPI.Dto.WorkingHoursDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;
using RandevuPlatformuAPI.Templates;

namespace RandevuPlatformuAPI.Services
{
    public class StaffServices : IStaffServices
    {
        private readonly ApiContext _context;
        private readonly IUserService _userService;

        public StaffServices(ApiContext context, IUserService userService)
        {
            _context = context;
            _userService = userService;
        }

        public async Task CreateStaffAsync(int businessId, CreateStaffDto createStaff)
        {

            if (createStaff == null) 
                throw new KeyNotFoundException("Oluşturulcak çallışan bulunamadı.");
            var staff = new Staff
            {
                FullName = createStaff.FullName,
                BusinessId = businessId,
                Title = createStaff.Title,
                Phone = Phone.Normalize(createStaff.Phone),
                Email = createStaff.Email,
                Color = createStaff.Color,

            };
            if (createStaff.IsUser == true)
            {
                var user = new CreateUsersDto
                {
                    FullName = staff.FullName,
                    Email = staff.Email,
                    BusinessId = businessId // buraya bakılcak yanlıs calısıyor olabilir
                };
                var userId = await _userService.CreateUser(businessId, user);
                staff.UserId = userId;

            }
            await _context.AddAsync(staff);
            await _context.SaveChangesAsync();

        }

        public async Task DeleteStaffAsync(int businessId, int staffId)
        {
            var staff = await _context.Staff.FirstOrDefaultAsync(x => x.BusinessId == businessId && x.Id == staffId);
            if (staff == null)
            {
                throw new KeyNotFoundException("İşletmeye ait çalışan bilgisine ulaşılamadı.");
            }
            staff.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<List<ListStaffDto>> GetAllStaffAsync(int businessId)
        {
            var business = await _context.Businesses.FindAsync(businessId);
            if (business != null && business.Staff != null)
            {
                return await _context.Staff.Where(x => x.BusinessId == businessId)
                    .Include(x => x.StaffServices)
                    .Select(x => new ListStaffDto
                    {
                        Id = x.Id,
                        FullName = x.FullName,
                        Title = x.Title,
                        Service = x.StaffServices.Select(s => new ServiceDto
                        {
                            Id = s.ServiceId,
                            Name = s.Services.Name,
                            IsActive = s.Services.IsActive
                        }).ToList(),
                        IsActive = x.IsActive,
                        Color = x.Color
                    }).ToListAsync();
            }
            throw new KeyNotFoundException("İşletmeye ait çalışan bulunamadı.");
        }

        public async Task<GetStaffByIdDto> GetStaffById(int businessId, int staffId)
        {
            var staff = await _context.Staff.FirstOrDefaultAsync(x => x.BusinessId == businessId && x.Id == staffId);

            if (staff != null)
            {
                return new GetStaffByIdDto
                {
                    Id = staff.Id,
                    FullName = staff.FullName,
                    Title = staff.Title,
                    Phone = staff.Phone,
                    Email = staff.Email,
                    Color = staff.Color,
                    IsUser = staff.UserId != null

                };
            }
            throw new KeyNotFoundException("İşletmeye ait çalışan bulunamadı.");

        }

        public async Task<GetStaffCalendarDto> GetStaffDetail(int businessId,int userId)
        {
            var staff = await _context.Staff.Include(x=>x.Business).Include(x => x.WorkingHours).Include(x => x.TimeOffs)
                    .Include(x => x.StaffServices).ThenInclude(ss => ss.Services)
                    .Where(x => x.BusinessId == businessId && x.IsActive == true &&x.UserId==userId).AsSplitQuery().FirstOrDefaultAsync();
            var response = new GetStaffCalendarDto();
            if (staff != null)
            {
                response=new GetStaffCalendarDto
                {
                    Id = staff.Id,
                    FullName = staff.FullName,
                    Color = staff.Color,
                    Service = staff.StaffServices.Where(x => x.Services.IsActive).Select(x => new ServiceDto
                    {
                        Id = x.ServiceId,
                        Name = x.Services.Name
                    }).ToList(),
                    WorkingHours = staff.WorkingHours.Select(x => new GetStaffWorkingHoursDto
                    {
                        DayOfWeek = x.DayOfWeek,
                        StartTime = x.StartTime,
                        EndTime = x.EndTime
                    }).ToList(),
                    TimeOffs = staff.TimeOffs.Where(x => x.EndAt >= DateTime.UtcNow).Select(x => new GetTimeOffsDto
                    {
                        Id=x.Id,
                        StaffId=x.StaffId,
                        StartAt = x.StartAt.ToLocal(staff.Business?.TimeZone),
                        EndAt = x.EndAt.ToLocal(staff.Business?.TimeZone),
                        Reason=x.Reason,
                        Status=x.Status
                    }).ToList(),
                    TimeZone=staff.Business?.TimeZone,
                    UsedTimeOffsInYear = staff.TimeOffs.Where(x => x.Status == TimeOffStatus.approved && x.StartAt.Year == DateTime.UtcNow.Year)
                        .Sum(x => Math.Round((x.EndAt - x.StartAt).TotalHours * 4) / 4)
                };
                return response;
            }
            throw new KeyNotFoundException("Giriş yapan çalışan bulunamadı.");
        }

        public async Task UpdateStaffAsync(int businessId, UpdateStaffDto updateStaff)
        {
            var staff = await _context.Staff.FirstOrDefaultAsync(x => x.BusinessId == businessId && x.Id == updateStaff.Id);
            if (staff == null)
                throw new KeyNotFoundException("Güncellenecek çalışan bulunamadı!");

            staff.FullName = updateStaff.FullName ?? staff.FullName;
            staff.Title = updateStaff.Title ?? staff.Title;
            staff.Phone = updateStaff.Phone ?? staff.Phone;
            staff.Email = updateStaff.Email ?? staff.Email;
            staff.Color = updateStaff.Color ?? staff.Color;
            if (staff.UserId == null && updateStaff.IsUser)
            {
                var user = new CreateUsersDto
                {
                    FullName = staff.FullName,
                    Email = staff.Email,
                    BusinessId = businessId // buraya bakılcak yanlıs calısıyor olabilir
                };
                var userId = await _userService.CreateUser(businessId, user);
                staff.UserId = userId;
            }
            await _context.SaveChangesAsync();

        }
        public async Task<List<ListServiceStaffDto>> GetServiceStaffAsync(string url_adi, int serviceId)
        {
            var staffs = await _context.Staff
                .Include(x => x.Business).Include(x => x.StaffServices).FirstOrDefaultAsync(x => x.Business.Slug == url_adi && x.StaffServices.Any(s => s.ServiceId == serviceId) && x.IsActive != false);
            if (staffs != null)
            {
                return new List<ListServiceStaffDto>
                {
                    new ListServiceStaffDto
                    {
                        Id=staffs.Id,
                        Name=staffs.FullName,
                        Title=staffs.Title,
                    }
                };
            }
            throw new KeyNotFoundException("İşletmenin bu hizmetini sunan çalışan bulunamadı");
        }

        public async Task IsActiveStaffAsync(int id)
        {
            var staff = await _context.Staff.FindAsync(id);
            if (staff == null)
                throw new KeyNotFoundException("Hizmet bulunamadı");

            if (staff.IsActive == true)
            {
                staff.IsActive = false;
            }
            else
            {
                staff.IsActive = true;
            }
            await _context.SaveChangesAsync();

        }

        public async Task<List<GetStaffCalendarDto>> GetListStaffCalendarAsync(int businessId)
        {
            var staffs = await _context.Staff.Include(x=>x.Business).Include(x => x.WorkingHours).Include(x => x.TimeOffs)
                    .Include(x => x.StaffServices).ThenInclude(ss => ss.Services)
                    .Where(x => x.BusinessId == businessId && x.IsActive == true).AsSplitQuery().ToListAsync();
            var response = new List<GetStaffCalendarDto>();
            if (staffs != null)
            {
                foreach (var staff in staffs)
                {
                    response.Add(new GetStaffCalendarDto
                    {
                        Id = staff.Id,
                        FullName = staff.FullName,
                        Color = staff.Color,
                        IsActive=staff.IsActive,
                        Service = staff.StaffServices.Where(x => x.Services.IsActive).Select(x => new ServiceDto
                        {
                            Id = x.ServiceId,
                            Name = x.Services.Name
                        }).ToList(),
                        WorkingHours = staff.WorkingHours.Select(x => new GetStaffWorkingHoursDto
                        {
                            DayOfWeek = x.DayOfWeek,
                            StartTime = x.StartTime,
                            EndTime = x.EndTime
                        }).ToList(),
                        TimeOffs = staff.TimeOffs.Select(x => new GetTimeOffsDto
                        {
                            Id=x.Id,
                            StaffId=x.StaffId,
                            StartAt = x.StartAt.ToLocal(staff.Business?.TimeZone),
                            EndAt = x.EndAt.ToLocal(staff.Business?.TimeZone),
                            Reason=x.Reason,
                            Status=x.Status
                        }).ToList(),
                        
                    });

                }
                ;
                return response;
            }
            throw new KeyNotFoundException("İşletmeye ait çalışan bulunamadı.");

        }

    }
}