# Time zone rules (UBS-106)

## Rules
1. **One business time zone: CET/CEST** (`BusinessTimeZone` in appsettings.json, IANA id `Europe/Tirane`).
   The agency, its clients (Kosovo, Albania) and the office (Belgium) are all in this zone and switch to
   summer time on the same EU dates, so no per-client time zone is needed.
2. **Audit timestamps stay UTC** (`CreatedAt`, `UpdatedAt`, `DeletedAt`). They record when the machine did
   something, not a business day.
3. **Business dates use the business zone, never UTC**: age, the 72-hour hold, the 30-day balance deadline,
   the 10-day passenger lock, auto-cancel. Code reads them from `IBusinessClock`, never from
   `DateTime.UtcNow` or `DateTime.Now`. Reason: between 00:00 and 01:00 CET (02:00 in summer) the UTC date
   is still yesterday, so a person turning 18 that night was rejected.
4. **Flight times are stored with their own offset.** The departure is local time in the business zone; the
   return is local time in Saudi Arabia (`Asia/Riyadh`, UTC+3, no daylight saving). Because Saudi Arabia has
   no daylight saving, the gap between the two zones changes twice a year.

## Storage type for flight times
`Package.DepartureAt` and `Package.ReturnAt`, `DateTimeOffset` (`datetimeoffset` in SQL Server).
They replace `DepartureDate` + `DepartureTime` and `ReturnDate` + `ReturnTime`: both columns were `DateTime`,
so each flight stored its date twice and the two values could disagree.
Chosen over `DateTime` + a zone column because one value holds the exact moment and its offset together.
Condition for reversing: a package that returns from an airport outside Saudi Arabia needs the zone per flight.

## Audit of DateTime.UtcNow (4 December 2026, develop)
- `AuthService.ValidateRegistration`: business date. Changed to `IBusinessClock.Today`.
- `AppDbContext` (SaveChanges audit fields), `AuthService.RegisterAsync` (`CreatedAt`),
  `AdminSeeder`, `InitialDataSeeder`: audit timestamps. Stay UTC (rule 2).
- Holds, deadlines, locks and auto-cancel: not built yet. They must use `IBusinessClock` (Sprint 8).