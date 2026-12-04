using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using UmrahBookingSystem.Application.Interfaces.Services;

namespace UmrahBookingSystem.Infrastructure.Services
{
    public class BusinessClock : IBusinessClock
    {
        // Saudi Arabia is UTC+3 all year (no daylight saving).
        private const string SaudiTimeZoneId = "Asia/Riyadh";

        private readonly TimeProvider _timeProvider;
        private readonly TimeZoneInfo _businessZone;
        private readonly TimeZoneInfo _saudiZone;

        public BusinessClock(TimeProvider timeProvider, IConfiguration configuration)
        {
            _timeProvider = timeProvider;

            var businessZoneId = configuration["BusinessTimeZone"]
                ?? throw new InvalidOperationException("BusinessTimeZone is not configured.");

            _businessZone = TimeZoneInfo.FindSystemTimeZoneById(businessZoneId);
            _saudiZone = TimeZoneInfo.FindSystemTimeZoneById(SaudiTimeZoneId);
        }

        public DateTimeOffset Now =>
            TimeZoneInfo.ConvertTime(_timeProvider.GetUtcNow(), _businessZone);

        public DateOnly Today => DateOnly.FromDateTime(Now.DateTime);

        public DateTimeOffset FromBusinessTime(DateTime localTime) =>
            ToOffset(localTime, _businessZone);

        public bool IsValidBusinessTime(DateTime localTime) =>
    !_businessZone.IsInvalidTime(DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified));

        public DateTimeOffset FromSaudiTime(DateTime localTime) =>
            ToOffset(localTime, _saudiZone);

        // A form posts a time with no zone (Kind = Unspecified); the zone decides the offset.
        private static DateTimeOffset ToOffset(DateTime localTime, TimeZoneInfo zone)
        {
            var unspecified = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified);
            return new DateTimeOffset(unspecified, zone.GetUtcOffset(unspecified));
        }
    }
}
