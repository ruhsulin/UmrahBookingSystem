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

        public async Task<Result<List<PackageDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var packages = await _packageRepository.GetListAsync(cancellationToken);
            return Result<List<PackageDto>>.Success(packages);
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
                // Decision 12: free seats start equal to capacity.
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

        // Copies the fields create and edit share. AvailableSpots and the cover image are set by the caller.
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
            package.MaxPassenger = input.MaxPassenger!.Value;
            package.BaggageAllowance = input.BaggageAllowance!.Value;
            package.InfantPrice = input.InfantPrice!.Value;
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