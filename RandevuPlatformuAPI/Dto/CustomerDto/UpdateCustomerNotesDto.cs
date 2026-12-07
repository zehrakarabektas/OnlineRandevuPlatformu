using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuApi.Dto.CustomerDto
{
    public class UpdateCustomerNotesDto
    {
        public int CustomerId{get;set;}
        public string? Notes{get;set;}
    }
}