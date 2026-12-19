using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UmrahBookingSystem.Application.DTOs.Packages;
using UmrahBookingSystem.Application.Interfaces.Services;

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

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            //var result = await _packageService.GetClientListAsync(cancellationToken);
            var result = await _packageService.GetClientListAsync(new ClientPackageFilterDto(), cancellationToken);
            if (result.IsFailure)
            {
                ViewData["Error"] = result.Errors[0].Message;
                return View(new List<ClientPackageCardDto>());
            }

            return View(result.Value);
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