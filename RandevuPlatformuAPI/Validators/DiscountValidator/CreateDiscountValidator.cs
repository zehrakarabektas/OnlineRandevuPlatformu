using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuAPI.Dto.DiscountDto;

namespace RandevuPlatformuAPI.Validators.DiscountValidator
{
    public class CreateDiscountValidator: AbstractValidator<CreateDiscountDto>
    {
        public CreateDiscountValidator()
        {
            RuleFor(x => x.Percent)
                .InclusiveBetween(1, 100).WithMessage("İndirim oranı 1 ile 100 arasında olmalı.");
            
            RuleFor(x => x.Description)
                .MaximumLength(100).WithMessage("Açıklama en fazla 100 karakter olabilir.");

            RuleFor(x => x.EndAt)
                .GreaterThan(DateTime.UtcNow).WithMessage("Bitiş tarihi geçmişte olamaz.")
                .When(x => x.EndAt.HasValue);

        }
    }
}