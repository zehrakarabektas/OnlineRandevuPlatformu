using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Models.ServiceViewModel
{
    public class ListServicesViewModel :ServiceBaseViewModel
    {
        public int DurationMinutes{get;set;}
        public decimal Price {get;set;}
        public int totalStaff{get;set;}

    }
}