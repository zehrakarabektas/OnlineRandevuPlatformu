using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuApi.Dto.CustomerDto;
using RandevuPlatformuAPI.Dto.CustomerDto;
using RandevuPlatformuAPI.Dto.PaginationDto;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<PageResultDto<BusinessCustomerDto>> GetListBusinessCustomerAsync(int businessId,int pageNumber);
        Task<CustomerDetailDto> GetCustomerDetailAsync(int businessId,int customerId);
        Task UpdateCustomerNoteAsyc(int businessId,UpdateCustomerNotesDto updateCustomerNotesDto);
        Task<int?> IsBusinessCustomer(int businessId,string phone);
    
    }
}