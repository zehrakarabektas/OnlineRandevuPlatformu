using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Templates
{
    public static class TimeZone
    {

        public static DateTime ToUtc(this DateTime local, string? timeZone) =>
            TimeZoneInfo.ConvertTimeToUtc(
                DateTime.SpecifyKind(local, DateTimeKind.Unspecified),
                TimeZoneInfo.FindSystemTimeZoneById(timeZone ?? "Europe/Istanbul"));

        public static DateTime ToLocal(this DateTime utc, string? timeZone) =>
            TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.SpecifyKind(utc, DateTimeKind.Utc),
                TimeZoneInfo.FindSystemTimeZoneById(timeZone ?? "Europe/Istanbul"));

    }
}