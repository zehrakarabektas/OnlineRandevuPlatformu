using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Templates
{
    public static class Phone
    {
        public static string Normalize(string? phone)
        {
            var digits = new string((phone ?? "").Where(char.IsDigit).ToArray());
            if (digits.StartsWith("90") && digits.Length == 12) digits = digits[2..];
            if (digits.Length == 10) digits = "0" + digits;
            return digits;
        } 
    }
}