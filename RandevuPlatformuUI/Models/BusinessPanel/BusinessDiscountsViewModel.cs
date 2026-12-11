using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Dto.DiscountDto;
using RandevuPlatformuUI.Dto.Service;

namespace RandevuPlatformuUI.Models.BusinessPanel
{
    public class BusinessDiscountsViewModel
    {
        public List<GetDiscountDto> Discounts{get;set;}=new();
        public List<ListServicesDto> Services{get;set;}=new();
    }
}