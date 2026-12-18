using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using UmrahBookingSystem.Application.Common.Results;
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
            if (result.IsFailure)
                return await ShowFormWithErrors(model, result.Errors, cancellationToken);

            return View("Summary", new BookingSummaryViewModel
            {
                PackageId = model.PackageId,
                Rooms = model.Rooms,
                TermsAccepted = model.TermsAccepted,
                IdempotencyKey = Guid.NewGuid(),    // one key per summary page
                Quote = result.Value!
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(BookingSummaryViewModel model, CancellationToken cancellationToken)
        {
            if (model.IdempotencyKey == Guid.Empty)
                return BadRequest();

            var dto = new CreateBookingDto
            {
                PackageId = model.PackageId,
                TermsAccepted = model.TermsAccepted,
                Rooms = ToRoomRequests(model),
                IdempotencyKey = model.IdempotencyKey
            };

            var result = await _bookingService.CreateAsync(dto, CurrentUserId(), cancellationToken);
            if (result.IsFailure)
                return await ShowFormWithErrors(model, result.Errors, cancellationToken);

            // PRG: a refresh on the hold page doesn't post the booking again.
            return RedirectToAction(nameof(Hold), new { id = result.Value!.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Hold(int id, CancellationToken cancellationToken)
        {
            var result = await _bookingService.GetHoldAsync(id, CurrentUserId(), cancellationToken);
            if (result.IsFailure)
                return NotFound();

            return View(result.Value);
        }

        private static QuoteBookingDto ToQuoteDto(BookingFormViewModel model) => new()
        {
            PackageId = model.PackageId,
            TermsAccepted = model.TermsAccepted,
            Rooms = ToRoomRequests(model)
        };

        // Empty rows are skipped, so "travels with row 2" must become a position in the
        // list the service gets. A block with travellers but no room type is kept,
        // so the service rejects it instead of dropping those travellers silently.
        private static List<BookingRoomRequestDto> ToRoomRequests(BookingFormViewModel model) =>
            model.Rooms
                .Select(r =>
                {
                    var kept = r.Travellers.Select((t, row) => (t, row)).Where(x => !IsEmptyRow(x.t)).ToList();
                    var position = kept.Select((x, i) => (x.row, i)).ToDictionary(p => p.row, p => p.i);

                    return new BookingRoomRequestDto
                    {
                        RoomType = r.RoomType ?? default,
                        Travellers = kept.Select(x => new BookingTravellerDto
                        {
                            FirstName = x.t.FirstName,
                            LastName = x.t.LastName,
                            DateOfBirth = x.t.DateOfBirth,
                            Gender = x.t.Gender,
                            TravelsWith = x.t.TravelsWith is int row && position.TryGetValue(row, out var p)
                                ? p : (int?)null    // an empty chosen row = no guardian -> rejected
                        }).ToList()
                    };
                })
                .Where(r => r.RoomType != default || r.Travellers.Count > 0)
                .ToList();

        private async Task<IActionResult> ShowFormWithErrors(BookingFormViewModel model,
            IEnumerable<Error> errors, CancellationToken cancellationToken)
        {
            foreach (var error in errors)
                ModelState.AddModelError(string.Empty, error.Message);

            var package = await _packageService.GetClientDetailsAsync(model.PackageId, cancellationToken);
            if (package.IsFailure)
                return NotFound();

            FillDisplay(model, package.Value!);
            return View("Create", model);
        }

        // The ClientOnly policy guarantees a logged-in user here.
        private string CurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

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