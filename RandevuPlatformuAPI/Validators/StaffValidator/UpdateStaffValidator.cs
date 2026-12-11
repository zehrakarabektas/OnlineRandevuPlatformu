using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuAPI.Dto.StaffDto;

namespace RandevuPlatformuAPI.Validators.StaffValidator
{
    public class UpdateStaffValidator : AbstractValidator<UpdateStaffDto>
    {
        public UpdateStaffValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Güncellenecek çalışan seçilmeli.");
    
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Ad soyad boş olamaz.")
                .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.")
                .When(x => x.FullName != null);
    
            RuleFor(x => x.Title)
                .MaximumLength(100).WithMessage("Unvan en fazla 100 karakter olabilir.");
    
            RuleFor(x => x.Phone)
                .MaximumLength(20).WithMessage("Telefon en fazla 20 karakter olabilir.")
                .Matches(@"^(\+?90)?\s*0?\s*5\d{2}\s*\d{3}\s*\d{2}\s*\d{2}$")
                .WithMessage("Geçerli bir cep telefonu girin (05xx xxx xx xx).")
                .When(x => !string.IsNullOrWhiteSpace(x.Phone));
    
            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Geçerli bir e-posta girin.")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olabilir.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));
    
            RuleFor(x => x.Color)
                .Matches("^#[0-9A-Fa-f]{6}$").WithMessage("Renk #RRGGBB biçiminde olmalı (örn. #4a90d9).")
                .When(x => x.Color != null);
            
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Giriş hesabı için e-posta zorunludur.")
                .When(x => x.IsUser);
        }
    }
}