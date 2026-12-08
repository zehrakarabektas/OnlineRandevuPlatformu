using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuAPI.Dto.BusinessDto;

namespace RandevuPlatformuAPI.Validators
{
    public class CreateBusinessValidator:AbstractValidator<CreateBusinessDto>
    {
        public CreateBusinessValidator()
        {
            RuleFor(x=>x.Name)
                .NotEmpty().WithMessage("İşletme adı zorunlu!")
                .MaximumLength(100).WithMessage("İşletme adı en fazla 150 karakter olabilir.");

            RuleFor(x => x.Url)
                .NotEmpty().WithMessage("URL adı zorunlu!")
                .Length(3, 100).WithMessage("URL adı 3 ile 100 karakter arasında olmalı.")
                .Matches(@"^[a-z0-9]+(-[a-z0-9]+)*$")
                .WithMessage("URL adı sadece küçük harf, rakam ve tire içerebilir (örn. kuafor-ayse).");
            
            RuleFor(x => x.ePosta)
                .EmailAddress().WithMessage("Geçerli bir e-posta girin.")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olabilir.")
                .When(x => !string.IsNullOrWhiteSpace(x.ePosta));

            RuleFor(x=>x.Phone)
                .MaximumLength(20).WithMessage("Telefon numarası en fazla 20 karakter olabilir.")
                .Matches(@"^[\d\s+()-]{7,20}$").WithMessage("Geçerli bir telefon girin.")
                .When(x => !string.IsNullOrWhiteSpace(x.Phone));
            
            RuleFor(x => x.user)
                .NotNull().WithMessage("Yetkili bilgileri zorunlu.")
                .SetValidator(new CreateUserValidator());


        }
    }
}