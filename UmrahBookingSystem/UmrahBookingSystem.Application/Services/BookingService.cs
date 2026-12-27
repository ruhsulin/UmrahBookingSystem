using System.Security.Cryptography;
using UmrahBookingSystem.Application.Common.Errors;
using UmrahBookingSystem.Application.Common.Exceptions;
using UmrahBookingSystem.Application.Common.Pricing;
using UmrahBookingSystem.Application.Common.Results;
using UmrahBookingSystem.Application.DTOs.Bookings;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Application.Interfaces.Services;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.Services
{
    public class BookingService : IBookingService
    {
        private const int MaxRoomsOnline = 3;       // bigger groups book through the office
        private const int OnlineCutoffDays = 7;     // slowest visa (Kosovan passport) takes about a week
        private const int FullPaymentDays = 30;     // balance deadline has already passed
        private const int InfantAgeLimit = 2;       // infant = under 2 on the return date
        private const int GuardianMinAge = 18;      // guardian 18+ on the departure date
        private const int HoldMinutes = 10;             // seats held while the client pays
        private const int MaxReferenceAttempts = 3;     // a reference collision is very rare
        private const string ReferenceAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // no 0/O, 1/I: easy to read over the phone
        private static readonly DateOnly EarliestDateOfBirth = new(1900, 1, 1);

        private readonly IPackageService _packageService;
        private readonly IBusinessClock _businessClock;
        private readonly IBookingRepository _bookingRepository;
        private readonly IUnitOfWork _unitOfWork;

        public BookingService(IPackageService packageService, IBusinessClock businessClock,
             IBookingRepository bookingRepository, IUnitOfWork unitOfWork)
        {
            _packageService = packageService;
            _businessClock = businessClock;
            _bookingRepository = bookingRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<BookingQuoteDto>> QuoteAsync(QuoteBookingDto dto, CancellationToken cancellationToken = default)
        {
            var packageResult = await _packageService.GetClientDetailsAsync(dto.PackageId, cancellationToken);
            if (packageResult.IsFailure)
                return Result<BookingQuoteDto>.Failure(BookingErrors.PackageNotFound);
            var package = packageResult.Value!;

            if (_businessClock.Now >= package.DepartureAt.AddDays(-OnlineCutoffDays))
                return Result<BookingQuoteDto>.Failure(BookingErrors.BookingClosed);

            var errors = new List<Error>();
            if (!dto.TermsAccepted) errors.Add(BookingErrors.TermsNotAccepted);
            if (dto.Rooms.Count == 0) errors.Add(BookingErrors.RoomRequired);
            if (dto.Rooms.Count > MaxRoomsOnline) errors.Add(BookingErrors.TooManyRooms);

            var departureDate = DateOnly.FromDateTime(package.DepartureAt.DateTime);
            var returnDate = DateOnly.FromDateTime(package.ReturnAt.DateTime);
            var infantPrice = package.InfantPrice ?? 0m;
            var quoteRooms = new List<BookingQuoteRoomDto>();
            decimal deposit = 0m;

            foreach (var room in dto.Rooms)
            {
                // The price comes from the package.
                var offered = package.Rooms.FirstOrDefault(r =>
                    r.RoomType == room.RoomType && r.PricePerPerson.HasValue);
                if (offered is null) { errors.Add(BookingErrors.RoomTypeNotOffered); continue; }

                var travellerErrors = ValidateTravellers(room.Travellers);
                if (travellerErrors.Count > 0) { errors.AddRange(travellerErrors); continue; }

                // Infants take no bed and no seat; their gender doesn't count for the room.
                var infants = room.Travellers.Where(t => IsInfant(t, returnDate)).ToList();
                var sleepers = room.Travellers.Except(infants).ToList();
                var beds = (int)room.RoomType;   

                if (sleepers.Count == 0) { errors.Add(BookingErrors.RoomEmpty); continue; }
                if (sleepers.Count > beds) errors.Add(BookingErrors.RoomOverCapacity);
                if (sleepers.Select(t => t.Gender).Distinct().Count() > 1 && sleepers.Count < beds)
                    errors.Add(BookingErrors.MixedRoomNotFull);
                if (!InfantsHaveGuardians(room.Travellers, infants, departureDate))
                    errors.Add(BookingErrors.InfantWithoutGuardian); 
                if (infants.Count > 0 && package.InfantPrice is null) errors.Add(BookingErrors.InfantPriceMissing);

                var price = offered.PricePerPerson!.Value;

                deposit += infants.Count * DepositCalculator.ForTraveller(price + infantPrice)
                         + (sleepers.Count - infants.Count) * DepositCalculator.ForTraveller(price);

                quoteRooms.Add(new BookingQuoteRoomDto
                {
                    RoomType = room.RoomType,
                    PricePerPerson = price,
                    TravellerCount = sleepers.Count,
                    InfantCount = infants.Count
                });
            }

            if (errors.Count > 0)
                return Result<BookingQuoteDto>.Failure(errors.Distinct().ToArray());

            var seatCount = quoteRooms.Sum(r => r.TravellerCount);
            if (seatCount > package.AvailableSpots)
                return Result<BookingQuoteDto>.Failure(BookingErrors.NotEnoughSeats);

            var infantCount = quoteRooms.Sum(r => r.InfantCount);
            var total = quoteRooms.Sum(r => r.PricePerPerson * r.TravellerCount) + infantCount * infantPrice;
            var isFullPayment = _businessClock.Now >= package.DepartureAt.AddDays(-FullPaymentDays);

            return Result<BookingQuoteDto>.Success(new BookingQuoteDto
            {
                PackageId = package.Id,
                PackageName = package.PackageName,
                DepartureAt = package.DepartureAt,
                ReturnAt = package.ReturnAt,
                Rooms = quoteRooms,
                SeatCount = seatCount,
                InfantCount = infantCount,
                InfantPrice = infantPrice,
                TotalPrice = total,
                AmountDueNow = isFullPayment ? total : deposit,
                IsFullPayment = isFullPayment
            });
        }

        public async Task<Result<BookingHoldDto>> CreateAsync(CreateBookingDto dto, string userId, CancellationToken cancellationToken = default)
        {
            // Every return before CommitAsync rolls back, including the seats taken.
            await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            // Same form sent twice: return the first booking. Inside the transaction, so a second
            // request waits for the first one's commit (the key row is locked) instead of seeing a hold.

            var existing = await _bookingRepository.GetByIdempotencyKeyAsync(userId, dto.IdempotencyKey, cancellationToken);
            if (existing is not null)
                return Result<BookingHoldDto>.Success(ToHoldDto(existing));

            var now = _businessClock.Now;

            // Until Hangfire: expired holds give their seats back before seats are counted.
            await _bookingRepository.ReleaseExpiredHoldsAsync(dto.PackageId, userId, now, cancellationToken);

            // The hold may be our own first click (double click): same key = same booking.
            if (await _bookingRepository.HasActiveHoldAsync(userId, cancellationToken))
                return await SameBookingOr(userId, dto.IdempotencyKey, BookingErrors.ActiveHoldExists, cancellationToken);

            var quoteResult = await QuoteAsync(dto, cancellationToken);
            if (quoteResult.IsFailure)
                return Result<BookingHoldDto>.Failure(quoteResult.Errors.ToArray());
            var quote = quoteResult.Value!;

            if (!await _bookingRepository.TakeSeatsAsync(dto.PackageId, quote.SeatCount, cancellationToken))
                return Result<BookingHoldDto>.Failure(BookingErrors.NotEnoughSeats);

            var roomIds = await _bookingRepository.GetPackageRoomIdsAsync(dto.PackageId, cancellationToken);
            var booking = BuildBooking(dto, quote, roomIds, userId, now);
            await _bookingRepository.InsertAsync(booking, cancellationToken);

            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    break;
                }
                catch (UniqueConstraintException)
                {
                    var first = await _bookingRepository.GetByIdempotencyKeyAsync(userId, dto.IdempotencyKey, cancellationToken);
                    if (first is not null)
                        return Result<BookingHoldDto>.Success(ToHoldDto(first));   

                    if (await _bookingRepository.HasActiveHoldAsync(userId, cancellationToken))
                        return Result<BookingHoldDto>.Failure(BookingErrors.ActiveHoldExists);   // second tab

                    if (attempt == MaxReferenceAttempts) throw;
                    booking.Reference = GenerateReference();   
                }
            }

            await transaction.CommitAsync(cancellationToken);
            return Result<BookingHoldDto>.Success(ToHoldDto(booking));
        }

        public async Task<Result<BookingHoldDto>> GetHoldAsync(int id, string userId, CancellationToken cancellationToken = default)
        {
            // NotFound: don't reveal that the Id exists.
            var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
            if (booking is null || booking.UserId != userId)
                return Result<BookingHoldDto>.Failure(BookingErrors.BookingNotFound);

            return Result<BookingHoldDto>.Success(ToHoldDto(booking));
        }

        public async Task<Result<int>> ConfirmAsync(int bookingId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var paidInTime = await _bookingRepository.ChangeStatusAsync(
                bookingId, BookingStatus.Pending, BookingStatus.Confirmed, cancellationToken);
            var messageCameLate = !paidInTime && await _bookingRepository.ChangeStatusAsync(
                bookingId, BookingStatus.Expired, BookingStatus.Confirmed, cancellationToken);

            var booking = await _bookingRepository.GetStateAsync(bookingId, cancellationToken);
            if (booking is null)
                return Result<int>.Failure(BookingErrors.BookingNotFound);

            // Still not Confirmed: it was cancelled, overdue or completed.
            if (booking.Status != BookingStatus.Confirmed)
                return Result<int>.Failure(BookingErrors.CannotConfirm);

            // Her seats were given back, so take them again. If they're gone, the booking stays Expired.
            if (messageCameLate &&
                !await _bookingRepository.TakeSeatsAsync(booking.PackageId, booking.SeatCount, cancellationToken))
                return Result<int>.Failure(BookingErrors.NotEnoughSeats);

            await transaction.CommitAsync(cancellationToken);
            return Result<int>.Success(bookingId);
        }

        public async Task<HoldReleaseDto> ReleaseExpiredHoldsAsync(CancellationToken cancellationToken = default)
        {
            var released = 0;
            var failures = new List<HoldReleaseFailure>();

            var expiredIds = await _bookingRepository.GetExpiredHoldIdsAsync(_businessClock.Now, cancellationToken);
            foreach (var id in expiredIds)
            {
                try
                {
                    // One transaction per hold
                    await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);
                    var wasPending = await _bookingRepository.ReleaseHoldAsync(id, cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    if (wasPending)
                        released++;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // This hold stays Pending and is tried again next minute. The others go on.
                    failures.Add(new HoldReleaseFailure(id, ex));
                }
            }

            return new HoldReleaseDto(released, failures);
        }

        // Field checks per traveller; each error is reported once per room.
        private List<Error> ValidateTravellers(List<BookingTravellerDto> travellers)
        {
            var errors = new List<Error>();
            var today = _businessClock.Today;

            foreach (var t in travellers)
            {
                if (string.IsNullOrWhiteSpace(t.FirstName) || string.IsNullOrWhiteSpace(t.LastName))
                    errors.Add(BookingErrors.NameRequired);

                if (t.DateOfBirth is null)
                    errors.Add(BookingErrors.DateOfBirthRequired);
                else
                {
                    var dob = DateOnly.FromDateTime(t.DateOfBirth.Value);
                    if (dob < EarliestDateOfBirth || dob > today)   // blocks year 0008 (UBS-106 test)
                        errors.Add(BookingErrors.DateOfBirthInvalid);
                }

                if (t.Gender is null || !Enum.IsDefined(t.Gender.Value))
                    errors.Add(BookingErrors.GenderRequired);
            }

            return errors.Distinct().ToList();
        }

        // The airline links each infant to one specific adult: the client chooses.
        private static bool InfantsHaveGuardians(List<BookingTravellerDto> travellers,
            List<BookingTravellerDto> infants, DateOnly departureDate)
        {
            var taken = new HashSet<int>();
            foreach (var infant in infants)
            {
                if (infant.TravelsWith is not int i || i < 0 || i >= travellers.Count)
                    return false;

                var guardian = travellers[i];
                if (infants.Contains(guardian) || !IsAdult(guardian, departureDate) || !taken.Add(i))
                    return false;
            }
            return true;
        }

        // The first request of a double click may have just committed: if the key exists,
        // answer with that booking; otherwise the error is real.
        private async Task<Result<BookingHoldDto>> SameBookingOr(string userId, Guid idempotencyKey, Error error, CancellationToken cancellationToken)
        {
            var first = await _bookingRepository.GetByIdempotencyKeyAsync(userId, idempotencyKey, cancellationToken);
            return first is not null
                ? Result<BookingHoldDto>.Success(ToHoldDto(first))
                : Result<BookingHoldDto>.Failure(error);
        }

        // Snapshots (price, room type) are copied, so later package edits don't change this booking.
        private static Booking BuildBooking(CreateBookingDto dto, BookingQuoteDto quote,
            Dictionary<RoomType, int> roomIds, string userId, DateTimeOffset now)
        {
            var returnDate = DateOnly.FromDateTime(quote.ReturnAt.DateTime);
            var booking = new Booking
            {
                Reference = GenerateReference(),
                IdempotencyKey = dto.IdempotencyKey,
                UserId = userId,
                PackageId = dto.PackageId,
                SeatCount = quote.SeatCount,
                TotalPrice = quote.TotalPrice,
                InfantPrice = quote.InfantCount > 0 ? quote.InfantPrice : null,
                HoldExpiresAt = now.AddMinutes(HoldMinutes),
                TermsAcceptedAt = now.UtcDateTime
            };

            for (var r = 0; r < dto.Rooms.Count; r++)
            {
                var request = dto.Rooms[r];
                var bookingRoom = new BookingRoom
                {
                    PackageRoomId = roomIds[request.RoomType],
                    RoomType = request.RoomType,
                    PricePerPerson = quote.Rooms[r].PricePerPerson
                };
                booking.BookingRooms.Add(bookingRoom);

                var passengers = request.Travellers.Select(t => new Passenger
                {
                    FirstName = t.FirstName!.Trim(),
                    LastName = t.LastName!.Trim(),
                    DateOfBirth = t.DateOfBirth!.Value.Date,
                    Gender = t.Gender!.Value
                }).ToList();

                for (var i = 0; i < passengers.Count; i++)
                {
                    // Only an infant gets a guardian.
                    if (IsInfant(request.Travellers[i], returnDate) && request.Travellers[i].TravelsWith is int g)
                        passengers[i].Guardian = passengers[g];

                    bookingRoom.Passengers.Add(passengers[i]);
                    booking.Passengers.Add(passengers[i]);
                }
            }

            return booking;
        }

        private static string GenerateReference()
            => "TP-" + RandomNumberGenerator.GetString(ReferenceAlphabet, 6);

        private static BookingHoldDto ToHoldDto(Booking b) => new()
        {
            Id = b.Id,
            Reference = b.Reference,
            Status = b.Status,
            HoldExpiresAt = b.HoldExpiresAt
        };

        // Still under 2 on the return date = infant for the whole trip.
        private static bool IsInfant(BookingTravellerDto t, DateOnly returnDate)
            => DateOnly.FromDateTime(t.DateOfBirth!.Value).AddYears(InfantAgeLimit) > returnDate;

        private static bool IsAdult(BookingTravellerDto t, DateOnly departureDate)
            => DateOnly.FromDateTime(t.DateOfBirth!.Value).AddYears(GuardianMinAge) <= departureDate;
    }
}