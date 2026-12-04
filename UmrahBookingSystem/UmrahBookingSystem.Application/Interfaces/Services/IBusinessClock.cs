using System;
using System.Collections.Generic;
using System.Text;

namespace UmrahBookingSystem.Application.Interfaces.Services
{
    public interface IBusinessClock
    {
        // Today's date in the business zone (CET/CEST).
        DateOnly Today { get; }

        // The current moment, with the business zone's offset (+01:00 or +02:00).
        DateTimeOffset Now { get; }

        // A wall-clock time in the business zone (e.g. the departure from Pristina)
        // becomes an exact moment with its offset.
        DateTimeOffset FromBusinessTime(DateTime localTime);

        // False for a wall-clock time that doesn't exist in the business zone
        // (e.g. 28-03-2027 02:30, when the clocks jump from 02:00 to 03:00).
        bool IsValidBusinessTime(DateTime localTime);

        // A wall-clock time in Saudi Arabia (e.g. the return from Jeddah), offset +03:00.
        DateTimeOffset FromSaudiTime(DateTime localTime);
    }
}
