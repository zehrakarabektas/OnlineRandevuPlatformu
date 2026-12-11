using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuAPI.Dto.Users;

namespace RandevuPlatformuAPI.Validators.UserValidator
{
    public class UpdateProfileValidator:AbstractValidator<UpdateProfileDto>
    {
        public UpdateProfileValidator()
        {
            RuleFor(x=>x.FullName)
                .NotEmpty().WithMessage("Ad soyad zorunlu!")
                .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");

            RuleFor(x=>x.Email)
                .NotEmpty().WithMessage("E-posta zorunlu.")
                .EmailAddress().WithMessage("Geçerli bir e-posta girin.")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olabilir.");
            
        }
    }
}