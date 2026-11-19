using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RandevuPlatformuUI.Dto.Staff;
using RandevuPlatformuUI.Dto.TimeOffs;
using RandevuPlatformuUI.Dto.WorkingHours;

namespace RandevuPlatformuUI.Models.StaffViewModel
{
    public class GetStaffByIdDetailViweModel
    {
        public GetStaffByIdDto Staff{get;set;}=new GetStaffByIdDto();
        public List<GetWorkingHoursDto> WorkingHours{get;set;}=new ();
        public List<GetTimeOffsDto> TimeOffs{get;set;}=new ();

    
    }
}