using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.CustomerDto;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class CustomerService:ICustomerService
    {
        private readonly ApiContext _context;

        public CustomerService(ApiContext context)
        {
            _context = context;
        }

        public async Task<CustomerDetailDto> GetCustomerDetailAsync(int id)
        {
            var customer=await _context.Customers.FindAsync(id);
            if(customer!=null)
            {
                return new CustomerDetailDto{
                    FullName=customer.FullName,
                    Email=customer.Email,
                    Phone=customer.Phone,
                    Notes=customer.Notes,
                    NotComingCount=customer.Appointments.Count(a=>a.Status==appointmentStatus.notComing)
                    // gecmis randevuları eklencek liste seklinde cagırılcak
                };
            }
            throw new NotImplementedException("Müşteri bulunamadı.");
        }

        public async Task<List<BusinessCustomerDto>> GetListBusinessCustomerAsync(int businessId)
        {
            var business= await _context.Businesses.FindAsync(businessId);
            if(business!=null&& business.Customers!=null)
            {
                return await _context.Customers.Where(x=>x.BusinessId==businessId)
                    .Select(x=> new BusinessCustomerDto
                    {
                        Id=x.BusinessId,
                        FullName=x.FullName,
                        Email=x.Email,
                        Phone=x.Phone,
                        TotalAppointments=x.Appointments.Count(),
                        LastAppointmentDate=x.Appointments.Max(a=>a.EndAt.Date)

                    }).ToListAsync();
            }
            throw new NotImplementedException("İşletme müşterisi bulunamadı.");
        }
    }
}