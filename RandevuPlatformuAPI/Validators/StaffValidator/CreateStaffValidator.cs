using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuAPI.Dto.StaffDto;

namespace RandevuPlatformuAPI.Validators
{
    public class CreateStaffValidator : AbstractValidator<CreateStaffDto>
    {
        public CreateStaffValidator()
        {
            RuleFor(x=>x.FullName)
                .NotEmpty().WithMessage("Çalışan ad soyad zorunlu!")
                .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");

            RuleFor(x=>x.Title)
                .MaximumLength(100).WithMessage("Unvan en fazla 100 karakter olabilir.");

            RuleFor(x => x.Phone)
                .MaximumLength(20).WithMessage("Telefon en fazla 20 karakter olabilir.")
                .Matches(@"^(\+?90)?\s*0?\s*5\d{2}\s*\d{3}\s*\d{2}\s*\d{2}$")
                .WithMessage("Geçerli bir cep telefonu girin (05xx xxx xx xx).")
                .When(x => !string.IsNullOrWhiteSpace(x.Phone));
             
            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Geçerli bir e-posta girin.")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olabilir.");

            RuleFor(x => x.Color)
                .NotEmpty().WithMessage("Renk seçilmeli.")
                .Matches("^#[0-9A-Fa-f]{6}$").WithMessage("Renk #RRGGBB biçiminde olmalı (örn. #4a90d9).");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Giriş hesabı için e-posta zorunludur.")
                .When(x => x.IsUser);
        }   
        
    }
}