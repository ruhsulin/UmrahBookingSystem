using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UmrahBookingSystem.Application.DTOs.Packages;
using UmrahBookingSystem.Application.Interfaces.Services;
using UmrahBookingSystem.Web.ViewModels.Packages;

namespace UmrahBookingSystem.Web.Controllers
{
    // Public: visitors browse packages without an account;to book it client must to login.
    [AllowAnonymous]
    public class PackagesController : Controller
    {
        private readonly IPackageService _packageService;

        public PackagesController(IPackageService packageService)
        {
            _packageService = packageService;
        }

        public async Task<IActionResult> Index(DateOnly? departureFrom, DateOnly? departureTo,
            decimal? minPrice, decimal? maxPrice, CancellationToken cancellationToken)
        {
            var model = new PackageListViewModel
            {
                DepartureFrom = departureFrom,
                DepartureTo = departureTo,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };

            // "abc" typed into the URL doesn't bind to a date or a number.
            if (!ModelState.IsValid)
                model.Errors.Add("Enter valid dates and prices.");

            if (model.Errors.Count == 0)
            {
                var filter = new ClientPackageFilterDto
                {
                    DepartureFrom = departureFrom,
                    DepartureTo = departureTo,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice
                };

                var result = await _packageService.GetClientListAsync(filter, cancellationToken);
                if (result.IsSuccess)
                {
                    model.Packages = result.Value!;
                    return View(model);
                }
                model.Errors.AddRange(result.Errors.Select(e => e.Message));
            }

            // A wrong filter: show the message and every package, never an empty page.
            var all = await _packageService.GetClientListAsync(new ClientPackageFilterDto(), cancellationToken);
            if (all.IsSuccess)
                model.Packages = all.Value!;

            return View(model);
        }

        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var result = await _packageService.GetClientDetailsAsync(id, cancellationToken);
            if (result.IsFailure)
                return NotFound(); 

            return View(result.Value);
        }
    }
}