using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UmrahBookingSystem.Application.Common.Errors;
using UmrahBookingSystem.Application.Common.Results;
using UmrahBookingSystem.Application.DTOs.Common;
using UmrahBookingSystem.Application.DTOs.Packages;
using UmrahBookingSystem.Application.Interfaces.Services;
using UmrahBookingSystem.Domain.Enums;
using UmrahBookingSystem.Web.Areas.Admin.ViewModels.Packages;

namespace UmrahBookingSystem.Web.Areas.Admin.Controllers
{
    public class PackagesController : AdminControllerBase
    {
        // One cover image (the storage service allows 5 MB) + form fields.
        private const long MaxUploadRequestBytes = 6 * 1024 * 1024;

        // Hotel rows on the form; unused rows are ignored (most packages have 2 hotels).
        private const int HotelRows = 3;

        private readonly IPackageService _packageService;
        private readonly IHotelService _hotelService;
        private readonly IServiceService _serviceService;
        private readonly IActivityService _activityService;

        public PackagesController(IPackageService packageService, IHotelService hotelService,
            IServiceService serviceService, IActivityService activityService)
        {
            _packageService = packageService;
            _hotelService = hotelService;
            _serviceService = serviceService;
            _activityService = activityService;
        }

        public async Task<IActionResult> Index(string? name, DateOnly? departureFrom, DateOnly? departureTo,
                                               PackageStatusFilter status, bool nightsMismatchOnly, 
                                               CancellationToken cancellationToken)
        {
            var model = new AdminPackageListViewModel
            {
                Name = name,
                DepartureFrom = departureFrom,
                DepartureTo = departureTo,
                Status = status,
                NightsMismatchOnly = nightsMismatchOnly
            };

            // "abc" typed into the URL doesn't bind to a date or a status.
            if (!ModelState.IsValid)
                model.Errors.Add("Enter valid filter values.");

            if (model.Errors.Count == 0)
            {
                var filter = new AdminPackageFilterDto
                {
                    Name = name,
                    DepartureFrom = departureFrom,
                    DepartureTo = departureTo,
                    Status = status,
                    NightsMismatchOnly = nightsMismatchOnly
                };

                var result = await _packageService.GetAdminListAsync(filter, cancellationToken);
                if (result.IsSuccess)
                {
                    model.Packages = result.Value!;
                    return View(model);
                }
                model.Errors.AddRange(result.Errors.Select(e => e.Message));
            }

            // A wrong filter: show the message and every package.
            var all = await _packageService.GetAdminListAsync(new AdminPackageFilterDto(), cancellationToken);
            if (all.IsSuccess)
                model.Packages = all.Value!;

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var result = await _packageService.GetDetailsAsync(id, cancellationToken);
            if (result.IsFailure)
                return NotFound(); // unknown or soft-deleted Id

            return View(result.Value);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var model = new CreatePackageViewModel();
            await PrepareFormAsync(model, cancellationToken);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxUploadRequestBytes)]
        public async Task<IActionResult> Create(CreatePackageViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                await PrepareFormAsync(model, cancellationToken);
                return View(model);
            }

            var dto = new CreatePackageDto
            {
                PackageName = model.PackageName,
                Description = model.Description,
                CoverImage = ToUploadDto(model.CoverImage),
                DepartureLocal = model.DepartureLocal,
                ReturnLocal = model.ReturnLocal,
                AirlineName = model.AirlineName,
                DepartureFlightNumber = model.DepartureFlightNumber,
                ReturnFlightNumber = model.ReturnFlightNumber,
                DepartureAirport = model.DepartureAirport,
                ArrivalAirport = model.ArrivalAirport,
                TransitAirport = model.TransitAirport,
                MaxPassenger = model.MaxPassenger,
                BaggageAllowance = model.BaggageAllowance,
                InfantPrice = model.InfantPrice,
                Rooms = model.Rooms,
                // An empty hotel row (no hotel chosen) is not a stay.
                Hotels = model.Hotels.Where(h => h.HotelId > 0).ToList(),
                ServiceIds = model.ServiceIds,
                ActivityIds = model.ActivityIds
            };

            Result<int> result;
            try
            {
                result = await _packageService.CreateAsync(dto, cancellationToken);
            }
            finally
            {
                dto.CoverImage?.Content.Dispose();
            }

            if (result.IsFailure)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Message);

                await PrepareFormAsync(model, cancellationToken);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var result = await _packageService.GetForEditAsync(id, cancellationToken);
            if (result.IsFailure || result.Value is null)
                return NotFound(); // unknown or soft-deleted Id

            var dto = result.Value;
            var model = new EditPackageViewModel
            {
                Id = dto.Id,
                Version = dto.Version,
                PackageName = dto.PackageName,
                Description = dto.Description,
                CurrentCoverImageUrl = dto.CurrentCoverImageUrl,
                DepartureLocal = dto.DepartureLocal,
                ReturnLocal = dto.ReturnLocal,
                AirlineName = dto.AirlineName,
                DepartureFlightNumber = dto.DepartureFlightNumber,
                ReturnFlightNumber = dto.ReturnFlightNumber,
                DepartureAirport = dto.DepartureAirport,
                ArrivalAirport = dto.ArrivalAirport,
                TransitAirport = dto.TransitAirport,
                MaxPassenger = dto.MaxPassenger,
                BaggageAllowance = dto.BaggageAllowance,
                InfantPrice = dto.InfantPrice,
                Rooms = dto.Rooms,
                Hotels = dto.Hotels,
                ServiceIds = dto.ServiceIds,
                ActivityIds = dto.ActivityIds
            };

            await PrepareFormAsync(model, cancellationToken);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxUploadRequestBytes)]
        public async Task<IActionResult> Edit(EditPackageViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                await PrepareFormAsync(model, cancellationToken);
                return View(model);
            }

            var dto = new UpdatePackageDto
            {
                Id = model.Id,
                Version = model.Version,
                PackageName = model.PackageName,
                Description = model.Description,
                NewCoverImage = ToUploadDto(model.NewCoverImage),
                DepartureLocal = model.DepartureLocal,
                ReturnLocal = model.ReturnLocal,
                AirlineName = model.AirlineName,
                DepartureFlightNumber = model.DepartureFlightNumber,
                ReturnFlightNumber = model.ReturnFlightNumber,
                DepartureAirport = model.DepartureAirport,
                ArrivalAirport = model.ArrivalAirport,
                TransitAirport = model.TransitAirport,
                MaxPassenger = model.MaxPassenger,
                BaggageAllowance = model.BaggageAllowance,
                InfantPrice = model.InfantPrice,
                Rooms = model.Rooms,
                Hotels = model.Hotels.Where(h => h.HotelId > 0).ToList(),
                ServiceIds = model.ServiceIds,
                ActivityIds = model.ActivityIds
            };

            Result<int> result;
            try
            {
                result = await _packageService.UpdateAsync(dto, cancellationToken);
            }
            finally
            {
                dto.NewCoverImage?.Content.Dispose();
            }

            if (result.IsFailure)
            {
                if (result.Errors.Contains(PackageErrors.NotFound))
                    return NotFound();

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Message);

                await PrepareFormAsync(model, cancellationToken);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _packageService.GetForEditAsync(id, cancellationToken);
            if (result.IsFailure || result.Value is null)
                return NotFound();

            return View(new DeletePackageViewModel
            {
                Id = result.Value.Id,
                PackageName = result.Value.PackageName,
                DepartureLocal = result.Value.DepartureLocal
            });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(DeletePackageViewModel model, CancellationToken cancellationToken)
        {
            var result = await _packageService.DeleteAsync(model.Id, cancellationToken);
            if (result.IsFailure)
            {
                if (result.Errors.Contains(PackageErrors.NotFound))
                    return NotFound();

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Message);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // Fills the rows and dropdowns the form needs; called on GET and after every failed post.
        private async Task PrepareFormAsync(CreatePackageViewModel model, CancellationToken cancellationToken)
        {
            model.Rooms = CompleteRoomRows(model.Rooms);
            model.Hotels = CompleteHotelRows(model.Hotels);
            model.HotelOptions = await GetHotelOptionsAsync(cancellationToken);
            model.ServiceOptions = await GetServiceOptionsAsync(cancellationToken);
            model.ActivityOptions = await GetActivityOptionsAsync(cancellationToken);
        }

        private async Task PrepareFormAsync(EditPackageViewModel model, CancellationToken cancellationToken)
        {
            model.Rooms = CompleteRoomRows(model.Rooms);
            model.Hotels = CompleteHotelRows(model.Hotels);
            model.HotelOptions = await GetHotelOptionsAsync(cancellationToken);
            model.ServiceOptions = await GetServiceOptionsAsync(cancellationToken);
            model.ActivityOptions = await GetActivityOptionsAsync(cancellationToken);
        }

        // One row per room type, so the admin always sees all four; typed prices are kept.
        private static List<PackageRoomDto> CompleteRoomRows(List<PackageRoomDto> rooms) =>
            Enum.GetValues<RoomType>()
                .Select(type => rooms.FirstOrDefault(r => r.RoomType == type)
                                ?? new PackageRoomDto { RoomType = type })
                .ToList();

        // Pads the hotel rows up to HotelRows; filled rows stay as they were.
        private static List<PackageHotelDto> CompleteHotelRows(List<PackageHotelDto> hotels)
        {
            var rows = hotels.ToList();
            while (rows.Count < HotelRows)
                rows.Add(new PackageHotelDto());
            return rows;
        }

        private async Task<IEnumerable<SelectListItem>> GetHotelOptionsAsync(CancellationToken cancellationToken)
        {
            var result = await _hotelService.GetAllAsync(cancellationToken);
            if (result.IsFailure || result.Value is null)
                return Enumerable.Empty<SelectListItem>();

            return result.Value
                .OrderBy(h => h.CityName).ThenBy(h => h.HotelName)
                .Select(h => new SelectListItem($"{h.HotelName} ({h.CityName}, {h.Stars}★)", h.Id.ToString()))
                .ToList();
        }

        private async Task<IEnumerable<SelectListItem>> GetServiceOptionsAsync(CancellationToken cancellationToken)
        {
            var result = await _serviceService.GetAllAsync(cancellationToken);
            if (result.IsFailure || result.Value is null)
                return Enumerable.Empty<SelectListItem>();

            return result.Value
                .OrderBy(s => s.ServiceName)
                .Select(s => new SelectListItem(s.ServiceName, s.Id.ToString()))
                .ToList();
        }

        private async Task<IEnumerable<SelectListItem>> GetActivityOptionsAsync(CancellationToken cancellationToken)
        {
            var result = await _activityService.GetAllAsync(cancellationToken);
            if (result.IsFailure || result.Value is null)
                return Enumerable.Empty<SelectListItem>();

            return result.Value
                .OrderBy(a => a.CityName).ThenBy(a => a.ActivityName)
                .Select(a => new SelectListItem($"{a.ActivityName} ({a.CityName})", a.Id.ToString()))
                .ToList();
        }

        // IFormFile → Stream at the Web edge: Application never sees ASP.NET types (UBS-51).
        private static ImageUploadDto? ToUploadDto(IFormFile? file) =>
            file is null || file.Length == 0 ? null : new ImageUploadDto(file.OpenReadStream(), file.FileName);
    }
}
