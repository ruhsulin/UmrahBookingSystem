using UmrahBookingSystem.Application.Common.Errors;
using UmrahBookingSystem.Application.Common.Exceptions;
using UmrahBookingSystem.Application.Common.Results;
using UmrahBookingSystem.Application.DTOs.Packages;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Application.Interfaces.Services;
using UmrahBookingSystem.Domain.Entities;
using PackageServiceLink = UmrahBookingSystem.Domain.Entities.PackageService;

namespace UmrahBookingSystem.Application.Services
{
    public class PackageService : IPackageService
    {
        private const int MaxNameLength = 250;
        private const int MaxDescriptionLength = 2500;
        private const int MaxAirlineLength = 250;
        private const int MaxFlightNumberLength = 25;
        private const int MaxAirportLength = 100;
        private const string ImageFolder = "packages";

        private readonly IPackageRepository _packageRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorageService _fileStorageService;
        private readonly IBusinessClock _businessClock;

        public PackageService(IPackageRepository packageRepository, IUnitOfWork unitOfWork,
            IFileStorageService fileStorageService, IBusinessClock businessClock)
        {
            _packageRepository = packageRepository;
            _unitOfWork = unitOfWork;
            _fileStorageService = fileStorageService;
            _businessClock = businessClock;
        }

        public async Task<Result<List<PackageDto>>> GetAdminListAsync(AdminPackageFilterDto filter, CancellationToken cancellationToken = default)
        {
            var errors = new List<Error>();
            ValidateDepartureRange(filter.DepartureFrom, filter.DepartureTo, errors);
            if (!Enum.IsDefined(filter.Status))
                errors.Add(PackageErrors.FilterStatusInvalid);
            if (errors.Count > 0)
                return Result<List<PackageDto>>.Failure(errors.ToArray());

            var (departureFrom, departureTo) = ToDepartureRange(filter.DepartureFrom, filter.DepartureTo);
            var name = string.IsNullOrWhiteSpace(filter.Name) ? null : filter.Name.Trim();

            var packages = await _packageRepository.GetAdminListAsync(
                _businessClock.Now, name, departureFrom, departureTo,
                filter.Status, filter.NightsMismatchOnly, cancellationToken);

            return Result<List<PackageDto>>.Success(packages);
        }

        public async Task<Result<List<ClientPackageCardDto>>> GetClientListAsync(ClientPackageFilterDto filter, CancellationToken cancellationToken = default)
        {
            var errors = new List<Error>();
            ValidateDepartureRange(filter.DepartureFrom, filter.DepartureTo, errors);
            if (filter.MinPrice < 0 || filter.MaxPrice < 0)
                errors.Add(PackageErrors.FilterPriceNegative);
            else if (filter.MinPrice > filter.MaxPrice)
                errors.Add(PackageErrors.FilterPriceRangeInvalid);
            if (errors.Count > 0)
                return Result<List<ClientPackageCardDto>>.Failure(errors.ToArray());

            var (departureFrom, departureTo) = ToDepartureRange(filter.DepartureFrom, filter.DepartureTo);

            // Business clock "now" for the agency.
            var packages = await _packageRepository.GetClientListAsync(
                _businessClock.Now, departureFrom, departureTo,
                filter.MinPrice, filter.MaxPrice, cancellationToken);

            return Result<List<ClientPackageCardDto>>.Success(packages);
        }

        // Dates come from the URL, so anyone can type anything. 
        private static void ValidateDepartureRange(DateOnly? from, DateOnly? to, List<Error> errors)
        {
            // Limits  protect AddDays(1): 31-12-9999 + 1 day would throw (500).
            if (from?.Year is < 2000 or > 2100 || to?.Year is < 2000 or > 2100)
                errors.Add(PackageErrors.FilterDateInvalid);
            else if (from > to)
                errors.Add(PackageErrors.FilterDateRangeInvalid);
        }

        // Days become moments on the business clock. 
        private (DateTimeOffset? From, DateTimeOffset? To) ToDepartureRange(DateOnly? from, DateOnly? to)
        {
            DateTimeOffset? start = from is DateOnly f
                ? _businessClock.FromBusinessTime(f.ToDateTime(TimeOnly.MinValue))
                : null;
            DateTimeOffset? end = to is DateOnly t
                ? _businessClock.FromBusinessTime(t.AddDays(1).ToDateTime(TimeOnly.MinValue))
                : null;
            return (start, end);
        }

        // Values come from the URL, checking them all so no one can type anuthing.
        private static List<Error> ValidateClientFilter(ClientPackageFilterDto filter)
        {
            var errors = new List<Error>();

            if (filter.DepartureFrom?.Year is < 2000 or > 2100
                || filter.DepartureTo?.Year is < 2000 or > 2100)
                errors.Add(PackageErrors.FilterDateInvalid);
            else if (filter.DepartureFrom > filter.DepartureTo)
                errors.Add(PackageErrors.FilterDateRangeInvalid);

            if (filter.MinPrice < 0 || filter.MaxPrice < 0)
                errors.Add(PackageErrors.FilterPriceNegative);
            else if (filter.MinPrice > filter.MaxPrice)
                errors.Add(PackageErrors.FilterPriceRangeInvalid);

            return errors;
        }
        public async Task<Result<UpdatePackageDto>> GetForEditAsync(int id, CancellationToken cancellationToken = default)
        {
            var package = await _packageRepository.GetForEditAsync(id, cancellationToken);
            if (package is null)
                return Result<UpdatePackageDto>.Failure(PackageErrors.NotFound);

            var dto = new UpdatePackageDto
            {
                Id = package.Id,
                Version = package.Version,
                PackageName = package.PackageName,
                Description = package.Description,
                CurrentCoverImageUrl = package.CoverImageUrl,
                // .DateTime is the wall-clock time in the stored offset: Albanian time out, Albanian time back in.
                DepartureLocal = package.DepartureAt.DateTime,
                ReturnLocal = package.ReturnAt.DateTime,
                AirlineName = package.AirlineName,
                DepartureFlightNumber = package.DepartureFlightNumber,
                ReturnFlightNumber = package.ReturnFlightNumber,
                DepartureAirport = package.DepartureAirport,
                ArrivalAirport = package.ArrivalAirport,
                TransitAirport = package.TransitAirport,
                MaxPassenger = package.MaxPassenger,
                BaggageAllowance = package.BaggageAllowance,
                InfantPrice = package.InfantPrice,
                Rooms = package.PackageRooms
                    .Select(r => new PackageRoomDto { RoomType = r.RoomType, PricePerPerson = r.PricePerPerson })
                    .ToList(),
                Hotels = package.PackageHotels
                    .OrderBy(h => h.StayOrder)
                    .Select(h => new PackageHotelDto { HotelId = h.HotelId, Nights = h.Nights, StayOrder = h.StayOrder })
                    .ToList(),
                ServiceIds = package.PackageServices.Select(s => s.ServiceId).ToList(),
                ActivityIds = package.PackageActivities.Select(a => a.ActivityId).ToList()
            };

            return Result<UpdatePackageDto>.Success(dto);
        }

        public async Task<Result<PackageDetailsDto>> GetDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            var details = await _packageRepository.GetDetailsAsync(id, cancellationToken);
            if (details is null)
                return Result<PackageDetailsDto>.Failure(PackageErrors.NotFound);

            // hotel 1 checks in on the departure date (early arrival counts as the previous night);
            var checkIn = DateOnly.FromDateTime(details.DepartureAt.DateTime);
            foreach (var hotel in details.Hotels) 
            {
                hotel.CheckIn = checkIn;
                hotel.CheckOut = checkIn.AddDays(hotel.Nights);
                checkIn = hotel.CheckOut;
            }

            // Sorted by enum value (Single = 1 … Quad = 4)
            details.Rooms = details.Rooms.OrderBy(r => r.RoomType).ToList();

            details.HotelNights = details.Hotels.Sum(h => h.Nights);
            return Result<PackageDetailsDto>.Success(details);
        }

        public async Task<Result<PackageDetailsDto>> GetClientDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            var result = await GetDetailsAsync(id, cancellationToken);
            if (result.IsFailure)
                return result;

            var details = result.Value!;

            if (details.NightsMismatch || details.Rooms.Count == 0)
                return Result<PackageDetailsDto>.Failure(PackageErrors.NotFound);

            details.IsDeparted = details.DepartureAt <= _businessClock.Now;

            return Result<PackageDetailsDto>.Success(details);
        }

        public async Task<Result<int>> UpdateAsync(UpdatePackageDto dto, CancellationToken cancellationToken = default)
        {
            var errors = await ValidateAsync(dto, cancellationToken);
            if (errors.Count > 0)
                return Result<int>.Failure(errors.ToArray());

            var package = await _packageRepository.GetForEditAsync(dto.Id, cancellationToken);
            if (package is null)
                return Result<int>.Failure(PackageErrors.NotFound);

            // The form was opened on an older version whileanother admin saved in between.
            if (package.Version != dto.Version)
                return Result<int>.Failure(PackageErrors.ChangedByAnotherAdmin);

            // Capacity can't go below booked seats.
            var newCapacity = dto.MaxPassenger!.Value;
            var bookedSeats = package.MaxPassenger - package.AvailableSpots;
            if (newCapacity < bookedSeats)
                return Result<int>.Failure(PackageErrors.MaxPassengerBelowBooked(bookedSeats));

            string? newCoverUrl = null;
            if (dto.NewCoverImage is not null)
            {
                var saved = await _fileStorageService.SaveAsync(
                    dto.NewCoverImage.Content, dto.NewCoverImage.FileName, ImageFolder, cancellationToken);
                if (saved.IsFailure)
                    return Result<int>.Failure(saved.Errors.ToArray());
                newCoverUrl = saved.Value!;
            }
            var oldCoverUrl = package.CoverImageUrl;

            // Raised on every save
            package.Version++;
            ApplyFields(package, dto);
            if (newCoverUrl is not null)
                package.CoverImageUrl = newCoverUrl;

            ReconcileRooms(package, dto.Rooms);
            ReconcileServices(package, dto.ServiceIds);
            ReconcileActivities(package, dto.ActivityIds);
            var (finalOrders, newHotels) = PrepareHotels(package, dto.Hotels);

            try
            {
                await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                if (newCapacity != package.MaxPassenger
                    && !await _packageRepository.ChangeCapacityAsync(package.Id, newCapacity, cancellationToken))
                {
                    await DeleteFileAsync(newCoverUrl);
                    return Result<int>.Failure(PackageErrors.SeatsSoldMeanwhile);
                }

                foreach (var (row, order) in finalOrders)
                    row.StayOrder = order;
                foreach (var row in newHotels)
                    package.PackageHotels.Add(row);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch (ConcurrencyConflictException)
            {
                // Another admin saved between our load and our save.
                await DeleteFileAsync(newCoverUrl);
                return Result<int>.Failure(PackageErrors.ChangedByAnotherAdmin);
            }
            catch (UniqueConstraintException)
            {
                // The transaction was disposed without commit, so both saves were rolled back.
                await DeleteFileAsync(newCoverUrl);
                return Result<int>.Failure(PackageErrors.DuplicateLink);
            }
            catch
            {
                await DeleteFileAsync(newCoverUrl);
                throw;
            }

            if (newCoverUrl is not null)
                await DeleteFileAsync(oldCoverUrl);

            return Result<int>.Success(package.Id);
        }
      
        public async Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var package = await _packageRepository.GetForEditAsync(id, cancellationToken);
            if (package is null)
                return Result<int>.Failure(PackageErrors.NotFound);

            if (await _packageRepository.HasBookingsAsync(id, cancellationToken))
                return Result<int>.Failure(PackageErrors.HasBookings);

            var coverUrl = package.CoverImageUrl;

            _packageRepository.DeleteWithDetails(package);
            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (ConcurrencyConflictException)
            {
                return Result<int>.Failure(PackageErrors.ChangedByAnotherAdmin);
            }

            await DeleteFileAsync(coverUrl);

            return Result<int>.Success(id);
        }

        public async Task<Result<int>> CreateAsync(CreatePackageDto dto, CancellationToken cancellationToken = default)
        {
            var errors = await ValidateAsync(dto, cancellationToken);
            if (dto.CoverImage is null)
                errors.Add(PackageErrors.CoverImageRequired);

            if (errors.Count > 0)
                return Result<int>.Failure(errors.ToArray());

            // Cheap checks first, side effects last (UBS-108): the file is written only after validation.
            var saved = await _fileStorageService.SaveAsync(
                dto.CoverImage!.Content, dto.CoverImage.FileName, ImageFolder, cancellationToken);
            if (saved.IsFailure)
                return Result<int>.Failure(saved.Errors.ToArray());

            var package = new Package
            {
                CoverImageUrl = saved.Value!,
                // free seats start equal to capacity.
                MaxPassenger = dto.MaxPassenger!.Value,
                AvailableSpots = dto.MaxPassenger!.Value,
                PackageRooms = dto.Rooms
                    .Where(r => r.PricePerPerson is not null)
                    .Select(r => new PackageRoom { RoomType = r.RoomType, PricePerPerson = r.PricePerPerson!.Value })
                    .ToList(),
                PackageHotels = dto.Hotels
                    .Select(h => new PackageHotel { HotelId = h.HotelId, Nights = h.Nights!.Value, StayOrder = h.StayOrder!.Value })
                    .ToList(),
                PackageServices = dto.ServiceIds.Distinct()
                    .Select(id => new PackageServiceLink { ServiceId = id })
                    .ToList(),
                PackageActivities = dto.ActivityIds.Distinct()
                    .Select(id => new PackageActivity { ActivityId = id })
                    .ToList()
            };
            ApplyFields(package, dto);

            await _packageRepository.InsertAsync(package, cancellationToken);

            // One SaveChangesAsync = one transaction: the package and every bridge row, or nothing.
            var saveError = await SaveChangesOrDeleteFileAsync(saved.Value, cancellationToken);
            if (saveError is not null)
                return Result<int>.Failure(saveError);

            return Result<int>.Success(package.Id);
        }

        private void ApplyFields(Package package, IPackageInput input)
        {
            package.PackageName = input.PackageName.Trim();
            package.Description = input.Description.Trim();
            package.DepartureAt = _businessClock.FromBusinessTime(input.DepartureLocal!.Value);
            package.ReturnAt = _businessClock.FromSaudiTime(input.ReturnLocal!.Value);
            package.AirlineName = input.AirlineName.Trim();
            package.DepartureFlightNumber = input.DepartureFlightNumber.Trim();
            package.ReturnFlightNumber = input.ReturnFlightNumber.Trim();
            package.DepartureAirport = input.DepartureAirport.Trim();
            package.ArrivalAirport = input.ArrivalAirport.Trim();
            package.TransitAirport = string.IsNullOrWhiteSpace(input.TransitAirport) ? null : input.TransitAirport.Trim();
            package.BaggageAllowance = input.BaggageAllowance!.Value;
            package.InfantPrice = input.InfantPrice!.Value;
        }

        private void ReconcileRooms(Package package, List<PackageRoomDto> rooms)
        {
            var wanted = rooms
                .Where(r => r.PricePerPerson is not null)
                .GroupBy(r => r.RoomType)
                .ToDictionary(g => g.Key, g => g.Last().PricePerPerson!.Value);

            var existing = package.PackageRooms.ToList();
            _packageRepository.RemoveLinks(existing.Where(r => !wanted.ContainsKey(r.RoomType)));

            foreach (var room in existing.Where(r => wanted.ContainsKey(r.RoomType)))
                room.PricePerPerson = wanted[room.RoomType];

            var existingTypes = existing.Select(r => r.RoomType).ToHashSet();
            foreach (var (type, price) in wanted.Where(w => !existingTypes.Contains(w.Key)))
                package.PackageRooms.Add(new PackageRoom { RoomType = type, PricePerPerson = price });
        }

        private void ReconcileServices(Package package, List<int> serviceIds)
        {
            var wanted = serviceIds.ToHashSet();
            var existing = package.PackageServices.ToList();
            _packageRepository.RemoveLinks(existing.Where(s => !wanted.Contains(s.ServiceId)));

            var existingIds = existing.Select(s => s.ServiceId).ToHashSet();
            foreach (var id in wanted.Where(id => !existingIds.Contains(id)))
                package.PackageServices.Add(new PackageServiceLink { ServiceId = id });
        }

        private void ReconcileActivities(Package package, List<int> activityIds)
        {
            var wanted = activityIds.ToHashSet();
            var existing = package.PackageActivities.ToList();
            _packageRepository.RemoveLinks(existing.Where(a => !wanted.Contains(a.ActivityId)));

            var existingIds = existing.Select(a => a.ActivityId).ToHashSet();
            foreach (var id in wanted.Where(id => !existingIds.Contains(id)))
                package.PackageActivities.Add(new PackageActivity { ActivityId = id });
        }

        private (List<(PackageHotel Row, int Order)> FinalOrders, List<PackageHotel> NewHotels)
            PrepareHotels(Package package, List<PackageHotelDto> hotels)
        {
            var wanted = hotels.ToDictionary(h => h.HotelId); 
            var existing = package.PackageHotels.ToList();
            var finalOrders = new List<(PackageHotel Row, int Order)>();

            _packageRepository.RemoveLinks(existing.Where(h => !wanted.ContainsKey(h.HotelId)));

            foreach (var row in existing.Where(h => wanted.ContainsKey(h.HotelId)))
            {
                var input = wanted[row.HotelId];
                row.Nights = input.Nights!.Value;
                finalOrders.Add((row, input.StayOrder!.Value));
                row.StayOrder += 100;
            }

            var existingIds = existing.Select(h => h.HotelId).ToHashSet();
            var newHotels = hotels
                .Where(h => !existingIds.Contains(h.HotelId))
                .Select(h => new PackageHotel { HotelId = h.HotelId, Nights = h.Nights!.Value, StayOrder = h.StayOrder!.Value })
                .ToList();

            return (finalOrders, newHotels);
        }

        private async Task<Error?> SaveChangesOrDeleteFileAsync(string? newFileUrl, CancellationToken cancellationToken)
        {
            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return null;
            }
            catch (UniqueConstraintException)
            {
                await DeleteFileAsync(newFileUrl);
                return PackageErrors.DuplicateLink;
            }
            catch
            {
                await DeleteFileAsync(newFileUrl);
                throw;
            }
        }

        private async Task DeleteFileAsync(string? url)
        {
            if (url is not null)
                await _fileStorageService.DeleteAsync(url, CancellationToken.None);
        }

        private async Task<List<Error>> ValidateAsync(IPackageInput input, CancellationToken cancellationToken)
        {
            var errors = new List<Error>();

            CheckText(errors, input.PackageName, MaxNameLength, PackageErrors.NameRequired, "Package name");
            CheckText(errors, input.Description, MaxDescriptionLength, PackageErrors.DescriptionRequired, "Description");
            CheckText(errors, input.AirlineName, MaxAirlineLength, PackageErrors.AirlineRequired, "Airline");
            CheckText(errors, input.DepartureFlightNumber, MaxFlightNumberLength, PackageErrors.DepartureFlightNumberRequired, "Departure flight number");
            CheckText(errors, input.ReturnFlightNumber, MaxFlightNumberLength, PackageErrors.ReturnFlightNumberRequired, "Return flight number");
            CheckText(errors, input.DepartureAirport, MaxAirportLength, PackageErrors.DepartureAirportRequired, "Departure airport");
            CheckText(errors, input.ArrivalAirport, MaxAirportLength, PackageErrors.ArrivalAirportRequired, "Arrival airport");
            if (!string.IsNullOrWhiteSpace(input.TransitAirport) && input.TransitAirport.Trim().Length > MaxAirportLength)
                errors.Add(PackageErrors.TooLong("Transit airport", MaxAirportLength));

            // Dates (UBS-106): departure in the business zone, return in Saudi time.
            int? tripNights = null;
            var departureValid = false;
            if (input.DepartureLocal is null)
                errors.Add(PackageErrors.DepartureRequired);
            else if (!_businessClock.IsValidBusinessTime(input.DepartureLocal.Value))
                errors.Add(PackageErrors.DepartureTimeDoesNotExist);
            else
                departureValid = true;

            if (input.ReturnLocal is null)
                errors.Add(PackageErrors.ReturnRequired);

            if (departureValid && input.ReturnLocal is not null)
            {
                var departureAt = _businessClock.FromBusinessTime(input.DepartureLocal!.Value);
                var returnAt = _businessClock.FromSaudiTime(input.ReturnLocal.Value);
                if (returnAt <= departureAt)
                    errors.Add(PackageErrors.ReturnBeforeDeparture);
                else
                    // Same count as the SQL in PackageRepository (GetListAsync, GetDetailsAsync). If you change one, change the others.
                    tripNights = (input.ReturnLocal.Value.Date - input.DepartureLocal.Value.Date).Days;
            }

            // Capacity and prices
            if (input.MaxPassenger is null or < 1)
                errors.Add(PackageErrors.MaxPassengerInvalid);
            if (input.BaggageAllowance is null or < 0)
                errors.Add(PackageErrors.BaggageAllowanceInvalid);
            if (input.InfantPrice is null)
                errors.Add(PackageErrors.InfantPriceRequired);
            else if (input.InfantPrice < 0)
                errors.Add(PackageErrors.InfantPriceNegative);

            // Rooms: an empty price means "not offered"; at least one must be priced (decision 1).
            if (input.Rooms.Any(r => !Enum.IsDefined(r.RoomType)))
                errors.Add(PackageErrors.RoomTypeInvalid);
            var pricedRooms = input.Rooms.Where(r => r.PricePerPerson is not null).ToList();
            if (pricedRooms.Count == 0)
                errors.Add(PackageErrors.RoomRequired);
            else if (pricedRooms.Any(r => r.PricePerPerson <= 0))
                errors.Add(PackageErrors.RoomPriceInvalid);

            // Hotels (UBS-112): nights and order > 0, no duplicates, nights add up to the trip.
            if (input.Hotels.Count == 0)
            {
                errors.Add(PackageErrors.HotelRequired);
            }
            else
            {
                var hotelIds = input.Hotels.Select(h => h.HotelId).ToList();
                if (hotelIds.Distinct().Count() != hotelIds.Count)
                    errors.Add(PackageErrors.HotelDuplicate);

                var nightsValid = input.Hotels.All(h => h.Nights is > 0);
                if (!nightsValid)
                    errors.Add(PackageErrors.NightsInvalid);

                if (!input.Hotels.All(h => h.StayOrder is > 0))
                    errors.Add(PackageErrors.StayOrderInvalid);
                else if (input.Hotels.Select(h => h.StayOrder).Distinct().Count() != input.Hotels.Count)
                    errors.Add(PackageErrors.StayOrderDuplicate);

                if (nightsValid && tripNights is not null)
                {
                    var hotelNights = input.Hotels.Sum(h => h.Nights!.Value);
                    if (hotelNights != tripNights)
                        errors.Add(PackageErrors.NightsDoNotMatchTrip(hotelNights, tripNights.Value));
                }

                // Never trust browser input (UBS-56): every hotel must exist and not be soft-deleted.
                if (!await _packageRepository.AllExistAsync<Hotel>(hotelIds, cancellationToken))
                    errors.Add(PackageErrors.HotelNotFound);
            }

            // Services (at least one) and activities (optional)
            if (input.ServiceIds.Count == 0)
                errors.Add(PackageErrors.ServiceRequired);
            else if (!await _packageRepository.AllExistAsync<Service>(input.ServiceIds, cancellationToken))
                errors.Add(PackageErrors.ServiceNotFound);

            if (!await _packageRepository.AllExistAsync<Activity>(input.ActivityIds, cancellationToken))
                errors.Add(PackageErrors.ActivityNotFound);

            return errors;
        }

        private static void CheckText(List<Error> errors, string? value, int max, Error required, string field)
        {
            if (string.IsNullOrWhiteSpace(value))
                errors.Add(required);
            else if (value.Trim().Length > max)
                errors.Add(PackageErrors.TooLong(field, max));
        }
    }
}