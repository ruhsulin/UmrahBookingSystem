using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace UmrahBookingSystem.Web.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Shown when the app crashes. 
        public IActionResult Error()
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

            var failure = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            if (failure is not null)
                _logger.LogError("Request {RequestId} failed at {Path}: {Message}",
                    requestId, failure.Path, failure.Error.Message);

            // A program that asks for JSON gets JSON, not a web page.
            if (Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase))
                return Problem();

            ViewData["RequestId"] = requestId;
            return View();
        }

        // Shown when a response has only a status code, like 404. 
        public IActionResult StatusPage(int id)
        {
            return View(id);
        }
    }
}