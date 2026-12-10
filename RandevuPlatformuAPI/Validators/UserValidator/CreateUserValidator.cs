using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuAPI.Dto.Users;

namespace RandevuPlatformuAPI.Validators
{
    public class CreateUserValidator : AbstractValidator<CreateUsersDto>
    {
        public CreateUserValidator()
        {
            RuleFor(x=>x.FullName)
                .NotEmpty().WithMessage("Ad soyad zorunlu!")
                .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");

            RuleFor(x=>x.Email)
                .NotEmpty().WithMessage("E-posta zorunlu.")
                .EmailAddress().WithMessage("Geçerli bir e-posta girin.")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olabilir.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre zorunlu.")
                .MinimumLength(8).WithMessage("Şifre en az 8 karakter olmalı.")
                .Matches("[A-Za-z]").WithMessage("Şifre en az bir harf içermeli.")
                .Matches("[0-9]").WithMessage("Şifre en az bir rakam içermeli.");
            
        }
    }
}