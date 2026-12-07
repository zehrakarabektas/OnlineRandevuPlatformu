using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuApi.Dto.CustomerDto;

namespace RandevuPlatformuAPI.Validators
{
    public class CustomerValidator: AbstractValidator<UpdateCustomerNotesDto>
    {
        public CustomerValidator()
        {
            RuleFor(x => x.CustomerId)
                .GreaterThan(0).WithMessage("Müşteri seçilmeli.");
    
            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Not en fazla 500 karakter olabilir.");
        }
    }

        
    
}