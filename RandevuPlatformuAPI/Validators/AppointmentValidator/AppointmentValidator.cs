using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuAPI.Dto.AppointmentDto;
using FluentValidation;
namespace RandevuPlatformuAPI.Validators
{
    public class AppointmentValidator:AbstractValidator<CreateAppointmentDto>
    {
        public AppointmentValidator()
        {
            RuleFor(x=>x.ServiceId)
                .GreaterThan(0).WithMessage("Hizmet seçiniz!");

            RuleFor(x=>x.StaffId)
                .GreaterThan(0).WithMessage("Geçersiz çalışan!")
                .When(x=>x.StaffId.HasValue && x.StaffId.Value!=0);

            RuleFor(x=>x.StartAt)
                .NotEmpty().WithMessage("Tarih ve saat seçilmeli!");

            RuleFor(x => x.CustomerName)
                .NotEmpty().WithMessage("Ad soyad zorunlu.")
                .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");

            RuleFor(x=>x.Email)
                .NotEmpty().WithMessage("Geçerli bir e-posta giriniz!")
                .EmailAddress().WithMessage("Geçerli bir e-posta giriniz!")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olabilir.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x=>x.Phone)
                .NotEmpty().WithMessage("Telefon numarası zorunlu.")
                .Matches(@"^0?5\d{9}$").WithMessage("Geçerli bir cep telefonu girin.");

            RuleFor(x => x.CustomerNote)
                .MaximumLength(500).WithMessage("Not en fazla 500 karakter olabilir.");

        }
    }
}