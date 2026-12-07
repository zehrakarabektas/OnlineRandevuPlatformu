using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Services.Availability
{
    public class AvailabilityResult
    {
        public bool IsSuccess { get; private init; }
        public string? Code { get; private init; }
        public string? Message { get; private init; }
        public List<string>? Details { get; private init; } = null;
        public Guid? CancelToken { get; set; }

        public static AvailabilityResult Success()=> new() {IsSuccess= true};
        public static AvailabilityResult Fail(string code,string message,List<string>? details=null)=> new()
            {IsSuccess=false,Code=code,Message=message,Details=details?? null};
    }
}