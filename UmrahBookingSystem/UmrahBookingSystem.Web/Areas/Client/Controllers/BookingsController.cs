using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UmrahBookingSystem.Application.DTOs.Bookings;
using UmrahBookingSystem.Application.DTOs.Packages;
using UmrahBookingSystem.Application.Interfaces.Services;
using UmrahBookingSystem.Web.Areas.Client.ViewModels.Bookings;

namespace UmrahBookingSystem.Web.Areas.Client.Controllers
{
    public class BookingsController : ClientControllerBase
    {
        private const int RoomBlocks = 3;       // max rooms online
        private const int TravellerRows = 6;    // 4 beds + 2 infants for more goes through the office

        private readonly IBookingService _bookingService;
        private readonly IPackageService _packageService;

        public BookingsController(IBookingService bookingService, IPackageService packageService)
        {
            _bookingService = bookingService;
            _packageService = packageService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int packageId, CancellationToken cancellationToken)
        {
            var package = await _packageService.GetClientDetailsAsync(packageId, cancellationToken);
            if (package.IsFailure)
                return NotFound();

            var model = new BookingFormViewModel { PackageId = packageId };
            for (int r = 0; r < RoomBlocks; r++)
            {
                var room = new BookingRoomFormViewModel();
                for (int t = 0; t < TravellerRows; t++)
                    room.Travellers.Add(new BookingTravellerDto());
                model.Rooms.Add(room);
            }

            FillDisplay(model, package.Value!);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingFormViewModel model, CancellationToken cancellationToken)
        {
            var result = await _bookingService.QuoteAsync(ToQuoteDto(model), cancellationToken);
            if (result.IsSuccess)
                return View("Summary", result.Value);

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Message);

            var package = await _packageService.GetClientDetailsAsync(model.PackageId, cancellationToken);
            if (package.IsFailure)
                return NotFound();

            FillDisplay(model, package.Value!);
            return View(model);
        }

        // Empty rows are skipped. A block with travellers but no room type is kept,
        // so the service rejects it instead of dropping those travellers silently.
        private static QuoteBookingDto ToQuoteDto(BookingFormViewModel model) => new()
        {
            PackageId = model.PackageId,
            TermsAccepted = model.TermsAccepted,
            Rooms = model.Rooms
                .Select(r => new BookingRoomRequestDto
                {
                    RoomType = r.RoomType ?? default,
                    Travellers = r.Travellers.Where(t => !IsEmptyRow(t)).ToList()
                })
                .Where(r => r.RoomType != default || r.Travellers.Count > 0)
                .ToList()
        };

        private static bool IsEmptyRow(BookingTravellerDto t) =>
            string.IsNullOrWhiteSpace(t.FirstName) && string.IsNullOrWhiteSpace(t.LastName)
            && t.DateOfBirth is null && t.Gender is null;

        // Only room types this package offers, with their price for the client to see.
        private static void FillDisplay(BookingFormViewModel model, PackageDetailsDto package)
        {
            model.PackageName = package.PackageName;
            model.RoomTypeOptions = package.Rooms
                .Where(r => r.PricePerPerson.HasValue)
                .Select(r => new SelectListItem(
                    $"{r.RoomType} ({(int)r.RoomType} beds) — €{r.PricePerPerson:N2} per person",
                    r.RoomType.ToString()));
        }
    }
}