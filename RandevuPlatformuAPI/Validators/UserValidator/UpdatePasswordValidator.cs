using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuAPI.Dto.Users;

namespace RandevuPlatformuAPI.Validators.UserValidator
{
    public class UpdatePasswordValidator:AbstractValidator<UpdatePasswordDto>
    {
        public UpdatePasswordValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Mevcut şifre zorunlu.");
            
            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("Yeni şifre zorunlu.")
                .MinimumLength(8).WithMessage("Şifre en az 8 karakter olmalı.")
                .Matches("[A-Za-z]").WithMessage("Şifre en az bir harf içermeli.")
                .Matches("[0-9]").WithMessage("Şifre en az bir rakam içermeli.");
        }
        
    }
}