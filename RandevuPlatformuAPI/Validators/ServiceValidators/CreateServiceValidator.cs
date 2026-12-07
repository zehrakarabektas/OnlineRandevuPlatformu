using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuAPI.Dto.ServicesDto;

namespace RandevuPlatformuAPI.Validators
{
    public class CreateServiceValidator : AbstractValidator<CreateServiceDto>
    {
        public CreateServiceValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Hizmet adı zorunlu!")
                .MaximumLength(150).WithMessage("Hizmet adı en fazla 150 karakter olabilir.");

            RuleFor(x=>x.Description)
                .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");
            
            RuleFor(x => x.DurationMinutes)
                .GreaterThan(0).WithMessage("Süre 0'dan büyük olmalı.");

            RuleFor(x => x.BufferMinutes)
                .GreaterThanOrEqualTo(0).WithMessage("Hazırlık süresi negatif olamaz!");
            
            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Fiyat negatif olamaz!")
                .PrecisionScale(10, 2, true).WithMessage("Fiyat en fazla 99.999.999,99 olabilir ve en fazla 2 ondalık basamak içerebilir.");
    
        }
    }
}