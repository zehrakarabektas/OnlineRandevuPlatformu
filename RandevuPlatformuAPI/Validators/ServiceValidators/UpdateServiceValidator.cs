using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using RandevuPlatformuAPI.Dto.ServicesDto;

namespace RandevuPlatformuAPI.Validators.ServiceValidators
{
    public class UpdateServiceValidator : AbstractValidator<UpdateServiceDto>
        {
            public UpdateServiceValidator()
            {
                RuleFor(x => x.Id)
                    .GreaterThan(0).WithMessage("Güncellenecek hizmet seçilmeli.");
        
                RuleFor(x => x.Name)
                    .NotEmpty().WithMessage("Hizmet adı boş olamaz!")
                    .MaximumLength(150).WithMessage("Hizmet adı en fazla 150 karakter olabilir.");
        
                RuleFor(x => x.Description)
                    .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");
        
                RuleFor(x => x.DurationMinutes)
                    .GreaterThan(0).WithMessage("Süre 0'dan büyük olmalı.");
        
                RuleFor(x => x.BufferMinutes)
                    .GreaterThanOrEqualTo(0).WithMessage("Hazırlık süresi negatif olamaz.");
        
                RuleFor(x => x.Price)
                    .GreaterThanOrEqualTo(0).WithMessage("Fiyat negatif olamaz!")
                    .PrecisionScale(10, 2, true).WithMessage("Fiyat en fazla 2 ondalık basamak içerebilir.");
        
                RuleForEach(x => x.StaffServices).ChildRules(ss =>
                {
                    ss.RuleFor(s => s.StaffId)
                        .GreaterThan(0).WithMessage("Geçersiz çalışan!");
        
                    ss.RuleFor(s => s.Price)
                        .GreaterThanOrEqualTo(0).WithMessage("Çalışana özel fiyat negatif olamaz!")
                        .PrecisionScale(10, 2, true).WithMessage("Çalışana özel fiyat en fazla 2 ondalık basamak içerebilir.");
                });
        
                RuleFor(x => x.StaffServices)
                    .Must(list => list == null || list.Select(s => s.StaffId).Distinct().Count() == list.Count)
                    .WithMessage("Aynı çalışan birden fazla kez eklenemez.");
            }
        }
}