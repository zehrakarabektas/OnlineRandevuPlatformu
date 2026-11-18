using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.ServicesDto;
using RandevuPlatformuAPI.Dto.StaffDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class ServiceServices : IServiceServices
    {
        private readonly ApiContext _context;

        public ServiceServices(ApiContext context)
        {
            _context = context;
        }

        public async Task CreateServiceAsync(int businessId,CreateServiceDto createServiceDto)
        {
            if(createServiceDto==null&& businessId==0)
            {
                throw new NotImplementedException("Oluşturulcak hizmet bulunamadı.");
            }
            var service=new Service
            {
                BusinessId=businessId,
                Name=createServiceDto.Name,
                Description=createServiceDto.Description,
                DurationMinutes=createServiceDto.DurationMinutes,
                BufferMinutes=createServiceDto.BufferMinutes,
                Price=createServiceDto.Price,
                StaffServices= createServiceDto.StaffIds.Select(staffId=> new StaffService{StaffId=staffId}).ToList()

            };
            await _context.Services.AddAsync(service);
            await _context.SaveChangesAsync();

            
        }

        public async Task IsActiveServiceAsync(int id)
        {
            var service=await _context.Services.FindAsync(id);
            if(service==null)
                throw new NotImplementedException("Hizmet bulunamadı");

            if (service.IsActive == true)
            {
                service.IsActive=false;
            }
            else
            {
                service.IsActive=true;
            }
            await _context.SaveChangesAsync();
            
        }

        public async Task<List<ListServicesDto>> GetAllServiceAsync(int businessId)
        {
            var business= await _context.Businesses.FindAsync(businessId);
            if (business != null&& business.Services!=null)
            {
                return  await _context.Services.Where(x => x.BusinessId == businessId)
                .Include(x=>x.StaffServices)
                .Select(
                    x=> new ListServicesDto
                    {
                        Id=x.Id,
                        Name=x.Name,
                        DurationMinutes=x.DurationMinutes,
                        Price=x.Price,
                        totalStaff=x.StaffServices.Count(),
                        IsActive=x.IsActive
                    }
                ).ToListAsync();
            }
            
            throw new NotImplementedException("İşletmeye ait kayıtlı hizmet bulunamadı.");
        }

       

        public async Task<GetServiceByIdDto> GetServiceByIdAsync(int serviceId,int businessId)
        {
            var service=await _context.Services.Include(x=>x.Business).Include(x=>x.StaffServices).ThenInclude(x=>x.Staff)
                .FirstOrDefaultAsync(x=>x.BusinessId==businessId&&x.Id==serviceId);
            if(service!=null)
            {
                return new GetServiceByIdDto
                {
                    Id=service.Id,
                    Name=service.Name,
                    Description=service.Description,
                    DurationMinutes=service.DurationMinutes,
                    BufferMinutes=service.BufferMinutes,
                    Price=service.Price,
                    StaffIds=service.StaffServices.Where(x=>x.Staff.IsActive)
                        .Select(x=>x.StaffId).ToList(),
                    IsActive=service.IsActive
                };
            }
            throw new NotImplementedException("Hizmet bulunamadı!");
        }


        public async Task UpdateServiceAsync(int businessId,UpdateServiceDto updateServiceDto)
        {
            var service= await _context.Services.Include(x=>x.StaffServices).FirstOrDefaultAsync(x=>x.Id==updateServiceDto.Id&&x.BusinessId==businessId);

            if(service==null )
            {
                throw new NotImplementedException("İşletmeye ait güncellenecek hizmet bulunamadı!");
            }

            _context.Entry(service).CurrentValues.SetValues(updateServiceDto);
            /*service.Name=updateServiceDto.Name??service.Name;
            service.Description=updateServiceDto.Description ?? service.Description;
            service.DurationMinutes=updateServiceDto.DurationMinutes?? service.DurationMinutes;
            service.BufferMinutes=updateServiceDto.BufferMinutes?? service.BufferMinutes;
            service.Price=updateServiceDto.Price?? service.Price;*/
            //staffservice tablo güncellenmesi eklencek
            updateServiceDto.StaffIds??= new List<int>();
            var deleteStaffs= service.StaffServices.Where(x=> !updateServiceDto.StaffIds.Contains(x.StaffId)).ToList();
            foreach(var d in deleteStaffs)
                _context.StaffServices.Remove(d);
        
            foreach(var s in updateServiceDto.StaffIds)
            {
                if (service.StaffServices.Any(x=>x.StaffId==s))
                    continue;
                else
                {
                    var stafServices= new StaffService
                    {
                        StaffId=s,
                        ServiceId=service.Id
                    };
                    await _context.StaffServices.AddAsync(stafServices);
                }
            }
            
            await _context.SaveChangesAsync();
        }
            
    }
}