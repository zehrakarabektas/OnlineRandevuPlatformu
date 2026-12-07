using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuAPI.Dto.TimeOffsDto;

namespace RandevuPlatformuAPI.Validators.TimeOffsValidator
{
    public class UpdateTimeOffsValidator:AbstractValidator<UpdateTimeOffsDto>
    {
        public UpdateTimeOffsValidator()
        {
            RuleFor(x=>x.StaffId)
                .GreaterThan(0).WithMessage("Geçerli bir çalışan seçiniz!");
            
            RuleFor(x => x.EndAt)
                .GreaterThan(x => x.StartAt)
                .WithMessage("Bitiş saati başlangıçtan sonra olmalı.");
            
            RuleFor(x => x.StartAt)
                .NotEmpty().WithMessage("Başlangıç tarihi seçiniz.");

            RuleFor(x => x.Reason)
                .MaximumLength(200).WithMessage("Açıklama en fazla 200 karakter olabilir.");
        }
        
    }
}