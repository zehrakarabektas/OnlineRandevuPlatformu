using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuApi.Dto.CustomerDto;
using RandevuPlatformuAPI.Dto.CustomerDto;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<List<BusinessCustomerDto>> GetListBusinessCustomerAsync(int businessId);
        Task<CustomerDetailDto> GetCustomerDetailAsync(int businessId,int customerId);
        Task UpdateCustomerNoteAsyc(int businessId,UpdateCustomerNotesDto updateCustomerNotesDto);

    }
}