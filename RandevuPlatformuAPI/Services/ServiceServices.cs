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

        public async Task CreateServiceAsync(CreateServiceDto createServiceDto)
        {
            if(createServiceDto==null)
            {
                throw new NotImplementedException("Oluşturulcak hizmet bulunamadı.");
            }
            var service=new Service
            {
                BusinessId=createServiceDto.BusinessId,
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

        public async Task DeleteServiceAsync(int id)
        {
            var service=await _context.Services.FindAsync(id);
            if(service==null)
                throw new NotImplementedException("Hizmet bulunamadı");

            service.IsActive=false;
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

       

        public Task<ServiceDetailDto> GetServiceByIdAsync(int id)
        {
            throw new NotImplementedException();
        }


        public async Task UpdateServiceAsync(UpdateServiceDto updateServiceDto)
        {
            var service= await _context.Services.FindAsync(updateServiceDto.Id);
            if(service==null)
            {
                throw new NotImplementedException("Güncellenecek hizmet bulunamadı!");
            }

            _context.Entry(service).CurrentValues.SetValues(updateServiceDto);
            /*service.Name=updateServiceDto.Name??service.Name;
            service.Description=updateServiceDto.Description ?? service.Description;
            service.DurationMinutes=updateServiceDto.DurationMinutes?? service.DurationMinutes;
            service.BufferMinutes=updateServiceDto.BufferMinutes?? service.BufferMinutes;
            service.Price=updateServiceDto.Price?? service.Price;*/
            //staffservice tablo güncellenmesi eklencek
            //service.StaffServices= updateServiceDto.StaffIds.Select(staffId=> new StaffService{StaffId=staffId}).ToList();
            await _context.SaveChangesAsync();
            
        }
    }
}