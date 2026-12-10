using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuAPI.Dto.BusinessDto;

namespace RandevuPlatformuAPI.Validators.BusinessValidator
{
    public class UpdateBusinessSettingValidator: AbstractValidator<UpdateBusinessSettingsDto>
    {
        public UpdateBusinessSettingValidator()
        {
            RuleFor(x=>x.Id)
                .GreaterThan(0).WithMessage("İşletme idsi 0'dan büyük olmalı!");
            RuleFor(x=>x.Name)
                .NotEmpty().WithMessage("İşletme adı zorunlu!")
                .MaximumLength(100).WithMessage("İşletme adı en fazla 150 karakter olabilir.");

            RuleFor(x => x.Slug)
                .NotEmpty().WithMessage("URL adı zorunlu!")
                .Length(3, 100).WithMessage("URL adı 3 ile 100 karakter arasında olmalı.")
                .Matches(@"^[a-z0-9]+(-[a-z0-9]+)*$")
                .WithMessage("URL adı sadece küçük harf, rakam ve tire içerebilir (örn. kuafor-ayse).");
            
            RuleFor(x => x.Eposta)
                .EmailAddress().WithMessage("Geçerli bir e-posta girin!")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olabilir.")
                .When(x => !string.IsNullOrWhiteSpace(x.Eposta));

            RuleFor(x=>x.Phone)
                .MaximumLength(20).WithMessage("Telefon numarası en fazla 20 karakter olabilir.")
                .Matches(@"^[\d\s+()-]{7,20}$").WithMessage("Geçerli bir telefon girin.")
                .When(x => !string.IsNullOrWhiteSpace(x.Phone));

            RuleFor(x=>x.Adress)
                .MaximumLength(300).WithMessage("Adres en fazla 300 karakter olabilir.");

            RuleFor(x => x.SlotMinutes)
                .Must(s => s == 15 || s == 30)
                .WithMessage("Slot süresi 15 ya da 30 dakika olmalı.");
            
            RuleFor(x => x.CancelLimitHours)
                .GreaterThan(0).WithMessage("İptal süresi 0'dan büyük olmalı.")
                .When(x => x.CancelLimitHours.HasValue);

            When(x => x.RewardEnabled, () =>
            {
                RuleFor(x => x.RewardEveryNthAppointment).InclusiveBetween(2, 50)
                    .WithMessage("Randevu sayısı 2 ile 50 arasında olmalı.");
                RuleFor(x => x.RewardDiscountRate).InclusiveBetween(1, 100)
                    .WithMessage("İndirim oranı 1 ile 100 arasında olmalı.");
            });
            
        }
    }
}