using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Models.ServiceViewModel;

namespace RandevuPlatformuUI.Models.StaffViewModel
{
    public class ListStaffViewModel
    {
        public int Id{get;set;}
        public string? FullName{get;set;}
        public string? Title{get;set;}
        public List<ServiceBaseViewModel> Service{get;set;}=new List<ServiceBaseViewModel>();
        public bool IsActive{get;set;}
        public string? Color{get;set;}

    }
    public class GetStaffViewModel:ListStaffViewModel
    {
        public string? Phone{get;set;}
        public string? Email{get;set;}
        
        
    }
}