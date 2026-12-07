using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuAPI.Dto.WorkingHoursDto;

namespace RandevuPlatformuAPI.Validators.WorkingHoursValidator
{
    public class CreateWorkingHoursValidator:AbstractValidator<CreateWorkingHoursDto>
    {
        public CreateWorkingHoursValidator()
        {
            RuleFor(x=>x.StaffId)
                .GreaterThan(0).WithMessage("Geçerli bir çalışan seçiniz!");
            
            RuleFor(x => x.DayOfWeek)
                .IsInEnum()
                .WithMessage("Gün 0 (Pazar) ile 6 (Cumartesi) arasında olmalı.");

            RuleFor(x => x.EndTime)
                .GreaterThan(x => x.StartTime)
                .WithMessage("Bitiş saati başlangıçtan sonra olmalı.");
        }
        
    }
}