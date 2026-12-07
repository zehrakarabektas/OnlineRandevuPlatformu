using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuApi.Dto.CustomerDto;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using RandevuPlatformuAPI.Dto.CustomerDto;
using RandevuPlatformuAPI.Dto.PaginationDto;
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

        public async Task<CustomerDetailDto> GetCustomerDetailAsync(int businessId,int customerId)
        {
            var customer=await _context.Customers
                    .Include(x=>x.Appointments).ThenInclude(x=>x.Staff)
                    .Include(x=>x.Appointments).ThenInclude(x=>x.Service)
                    .FirstOrDefaultAsync(x=>x.BusinessId==businessId && x.Id==customerId);

            if(customer!=null)
            {
                return new CustomerDetailDto{
                    CustomerId=customer.Id,
                    FullName=customer.FullName,
                    Email=customer.Email,
                    Phone=customer.Phone,
                    Notes=customer.Notes,
                    TotalCount= customer.Appointments.Count(),
                    CancelledCount= customer.Appointments.Count(a=>a.Status==appointmentStatus.cancelled),
                    NotComingCount=customer.Appointments.Count(a=>a.Status==appointmentStatus.notComing),
                    LastAppointment = customer.Appointments.Where(x => x.EndAt <= DateTime.UtcNow)
                        .Select(x => new BusinessAppointmentDto //daha iyi hali ile dondurmem gerekiyor 
                        {
                            Id = x.Id,
                            StartAt = x.StartAt,
                            EndAt = x.EndAt,
                            Status = x.Status,
                            Price = x.Price,
                            Service=x.Service.Name,
                            Staff=x.Staff.FullName,
                            StaffColor=x.Staff.Color

                        }).OrderByDescending(x=>x.StartAt).ToList()
                    // gecmis randevuları eklencek liste seklinde cagırılcak
                };
            }
            throw new KeyNotFoundException("İşletmeye ait müşteri bulunamadı.");
        }

        public async Task<PageResultDto<BusinessCustomerDto>> GetListBusinessCustomerAsync(int businessId,int pageNumber)
        {
            var business= await _context.Businesses.Include(x=>x.Customers).FirstOrDefaultAsync(x=>x.Id==businessId);
            if(business!=null&& business.Customers!=null)
            {
                var customerTotal= _context.Customers.Where(x=>x.BusinessId==businessId).Count();
    
                var customers= await _context.Customers.Where(x=>x.BusinessId==businessId)
                    .Skip((pageNumber-1)*7).Take(7)
                    .Select(x=> new BusinessCustomerDto
                    {
                        Id=x.Id,
                        FullName=x.FullName,
                        Email=x.Email,
                        Phone=x.Phone,
                        TotalAppointments=x.Appointments.Count(),
                        LastAppointmentDate=x.Appointments.Max(a=>a.EndAt.Date)

                    }).ToListAsync();
                return new PageResultDto<BusinessCustomerDto>
                {
                    items=customers,
                    totalItems=customerTotal,
                    pageSize=7,
                    pageNumber=pageNumber,

                };
            }
            throw new KeyNotFoundException("İşletme müşterisi bulunamadı.");
        }
        public async Task UpdateCustomerNoteAsyc(int businessId,UpdateCustomerNotesDto updateCustomerNotesDto)
        {
            var customer=await _context.Customers.Where(x=>x.BusinessId==businessId&& x.Id==updateCustomerNotesDto.CustomerId).FirstOrDefaultAsync();
            if (customer == null)
            {
                throw new KeyNotFoundException("İşletme müşterisi bulunamadı.");
            }
            customer.Notes= updateCustomerNotesDto.Notes;
            await _context.SaveChangesAsync();

        }
        public async Task<int?> IsBusinessCustomer(int businessId,string phone)
        {
            var customer= await _context.Customers.Where(x=>x.BusinessId==businessId&& x.Phone==phone).FirstOrDefaultAsync();
            if (customer != null)
            {
                return customer.Id;
            }
            return null;
            
        }
    }
}