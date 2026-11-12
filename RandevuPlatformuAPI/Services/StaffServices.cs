using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.ServicesDto;
using RandevuPlatformuAPI.Dto.StaffDto;
using RandevuPlatformuAPI.Dto.Users;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class StaffServices : IStaffServices
    {
        private readonly ApiContext _context;
        private readonly IUserService _userService;

        public StaffServices(ApiContext context,IUserService userService)
        {
            _context = context;
            _userService=userService;
        }

        public async Task CreateStaffAsync(CreateStaffDto createStaff)
        {
        
            if(createStaff==null)
                throw new NotImplementedException("Oluşturulcak çallışan bulunamadı.");
            var staff= new Staff
            {
                FullName=createStaff.FullName,
                BusinessId=createStaff.BusinessId,
                Title=createStaff.Title,
                Phone=createStaff.Phone,
                Email=createStaff.Email,
                Color=createStaff.Color
            };
            if (createStaff.IsUser == true)
            { 
                var user= new CreateUsersDto
                {
                    FullName=staff.FullName,
                    Email=staff.Email,
                    BusinessId=createStaff.BusinessId // buraya bakılcak yanlıs calısıyor olabilir
                };
                await _userService.CreateUser(user);
            }
            await _context.AddAsync(staff);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteStaffAsync(int staffId)
        {
            var staff=await _context.Staff.FindAsync(staffId);
            if(staff==null)
            {
                throw new NotImplementedException("Çalışan bilgisine ulaşılamadı.");
            }
            staff.IsActive=false;
            await _context.SaveChangesAsync();
        }

        public async Task<List<ListStaffDto>> GetAllStaffAsync(int businessId)
        {
            var business= await _context.Businesses.FindAsync(businessId);
            if(business!=null && business.Staff!=null)
            {
                return await _context.Staff.Where(x=>x.BusinessId==businessId)
                    .Include(x=>x.StaffServices)
                    .Select(x=> new ListStaffDto
                    {
                        Id=x.Id,
                        FullName=x.FullName,
                        Title=x.Title,
                        Service =x.StaffServices.Select(s=> new ServiceDto
                        {
                            Id=s.ServiceId,
                            Name=s.Services.Name,
                            IsActive=s.Services.IsActive
                        }).ToList(),
                        IsActive=x.IsActive,
                        Color=x.Color
                    }).ToListAsync();
            }
            throw new NotImplementedException("İşletmeye ait çalışan bulunamadı.");
        }

        public async Task<GetStaffDto> GetStaffById(int id)
        {
            var staff= await _context.Staff.FindAsync(id);
                
            if(staff!=null)
            {
                return new GetStaffDto
                {
                    Id=staff.Id,
                    FullName=staff.FullName,
                    Title=staff.Title,
                    Phone=staff.Phone,
                    IsActive=staff.IsActive,
                    Email=staff.Email,
                    Color=staff.Color

                };
            }
            throw new NotImplementedException("Çalışan bulunamadı.");
            
            
        }

        public async Task<StaffDetailDto> GetStaffDetail(int id)
        {
            var staff= await _context.Staff.FindAsync(id);
            if(staff==null)
                throw new NotImplementedException("İlgili çalışan bulunamadı.");
            return new StaffDetailDto{
                Id=staff.Id,
                //WorkingHours = staff.WorkingHours.Select{},
                //TimeOffs=staff.TimeOffs.Select

            };
        }

        public async Task UpdateStaffAsync(UpdateStaffDto updateStaff)
        {
            var staff=await _context.Staff.FindAsync(updateStaff.Id);
            if(staff==null)
                throw new NotImplementedException("Güncellenecek çalışan bulunamadı!");

            staff.FullName=updateStaff.FullName??staff.FullName;
            staff.Title=updateStaff.Title??staff.Title;
            staff.Phone=updateStaff.Phone ?? staff.Phone;
            staff.Email=updateStaff.Email?? staff.Email;
            staff.Color=updateStaff.Color?? staff.Color;
            await _context.SaveChangesAsync();
        
        }
        public async Task<List<ListServiceStaffDto>> GetServiceStaffAsync(string url_adi, int serviceId)
        {
            var staffs=await _context.Staff
                .Include(x=>x.Business).Include(x=>x.StaffServices).FirstOrDefaultAsync(x=>x.Business.Slug==url_adi && x.StaffServices.Any(s=>s.ServiceId==serviceId)&& x.IsActive!=false);
            if(staffs!=null)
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
            throw new NotImplementedException("İşletmenin bu hizmetini sunan çalışan bulunamadı");
        }
        


       
    }
}