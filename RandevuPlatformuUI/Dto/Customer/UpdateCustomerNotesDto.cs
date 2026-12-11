using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Dto.Customer
{
    public class UpdateCustomerNotesDto
    {
        public int CustomerId{get;set;}
        public string? Notes{get;set;}
    }
}