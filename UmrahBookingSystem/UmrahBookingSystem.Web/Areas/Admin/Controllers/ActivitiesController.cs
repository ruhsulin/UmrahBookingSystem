using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UmrahBookingSystem.Application.Common.Results;
using UmrahBookingSystem.Application.DTOs.Activities;
using UmrahBookingSystem.Application.DTOs.Common;
using UmrahBookingSystem.Application.Interfaces.Services;
using UmrahBookingSystem.Web.Areas.Admin.ViewModels;
using UmrahBookingSystem.Web.Areas.Admin.ViewModels.Activities;

namespace UmrahBookingSystem.Web.Areas.Admin.Controllers
{
    public class ActivitiesController : AdminControllerBase
    {
        // 10 images x 5 MB + form fields.
        private const long MaxUploadRequestBytes = 55 * 1024 * 1024;

        private readonly IActivityService _activityService;
        private readonly ICityService _cityService;

        public ActivitiesController(IActivityService activityService, ICityService cityService)
        {
            _activityService = activityService;
            _cityService = cityService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await _activityService.GetAllAsync(cancellationToken);

            if (result.IsFailure)
            {
                ViewData["Error"] = result.Errors[0].Message;
                return View(Enumerable.Empty<ActivityDto>());
            }

            return View(result.Value);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var model = new CreateActivityViewModel
            {
                Cities = await GetCityOptionsAsync(cancellationToken)
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxUploadRequestBytes)]
        public async Task<IActionResult> Create(CreateActivityViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                model.Cities = await GetCityOptionsAsync(cancellationToken);
                return View(model);
            }

            var dto = new CreateActivityDto
            {
                ActivityName = model.ActivityName,
                Description = model.Description,
                CityId = model.CityId,
                StreetName = model.StreetName,
                DoorNumber = model.DoorNumber,
                PostalCode = model.PostalCode,
                Images = ToUploadDtos(model.Images)
            };

            Result<int> result;
            try
            {
                result = await _activityService.CreateAsync(dto, cancellationToken);
            }
            finally
            {
                DisposeUploads(dto.Images);
            }

            if (result.IsFailure)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Message);

                model.Cities = await GetCityOptionsAsync(cancellationToken);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var result = await _activityService.GetForEditAsync(id, cancellationToken);
            if (result.IsFailure || result.Value is null)
                return NotFound();

            var dto = result.Value;
            var model = new EditActivityViewModel
            {
                Id = dto.Id,
                ActivityName = dto.ActivityName,
                Description = dto.Description,
                CityId = dto.CityId,
                StreetName = dto.StreetName,
                DoorNumber = dto.DoorNumber,
                PostalCode = dto.PostalCode,
                ExistingImages = dto.Images,
                Cities = await GetCityOptionsAsync(cancellationToken)
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxUploadRequestBytes)]
        public async Task<IActionResult> Edit(EditActivityViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                await ReloadEditModelAsync(model, cancellationToken);
                return View(model);
            }

            var dto = new UpdateActivityDto
            {
                Id = model.Id,
                ActivityName = model.ActivityName,
                Description = model.Description,
                CityId = model.CityId,
                StreetName = model.StreetName,
                DoorNumber = model.DoorNumber,
                PostalCode = model.PostalCode
            };

            var result = await _activityService.UpdateAsync(dto, cancellationToken);
            if (result.IsFailure)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Message);

                await ReloadEditModelAsync(model, cancellationToken);
                return View(model);
            }

            var uploads = ToUploadDtos(model.Images);
            Result<int> imagesResult;
            try
            {
                imagesResult = await _activityService.AddImagesAsync(model.Id, uploads, cancellationToken);
            }
            finally
            {
                DisposeUploads(uploads);
            }

            if (imagesResult.IsFailure)
            {
                ModelState.AddModelError(string.Empty, "The activity details were saved, but the images were not added:");
                foreach (var error in imagesResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Message);

                await ReloadEditModelAsync(model, cancellationToken);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int activityId, int imageId, CancellationToken cancellationToken)
        {
            var result = await _activityService.DeleteImageAsync(activityId, imageId, cancellationToken);
            if (result.IsFailure)
                TempData["Error"] = result.Errors[0].Message;

            return RedirectToAction(nameof(Edit), new { id = activityId });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _activityService.GetForEditAsync(id, cancellationToken);
            if (result.IsFailure || result.Value is null)
                return NotFound();

            return View(new DeleteActivityViewModel { Id = id, ActivityName = result.Value.ActivityName });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var result = await _activityService.DeleteAsync(id, cancellationToken);

            if (result.IsFailure)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Message);

                var activity = await _activityService.GetForEditAsync(id, cancellationToken);
                return View("Delete", new DeleteActivityViewModel
                {
                    Id = id,
                    ActivityName = activity.Value?.ActivityName ?? string.Empty
                });
            }

            return RedirectToAction(nameof(Index));
        }

        // ---------- Helpers ----------

        private async Task<IEnumerable<SelectListItem>> GetCityOptionsAsync(CancellationToken cancellationToken)
        {
            var result = await _cityService.GetAllAsync(cancellationToken);
            if (result.IsFailure || result.Value is null)
                return Enumerable.Empty<SelectListItem>();

            return result.Value
                .OrderBy(c => c.CityName)
                .Select(c => new SelectListItem(c.CityName, c.Id.ToString()));
        }

        private async Task ReloadEditModelAsync(EditActivityViewModel model, CancellationToken cancellationToken)
        {
            model.Cities = await GetCityOptionsAsync(cancellationToken);
            var activity = await _activityService.GetForEditAsync(model.Id, cancellationToken);
            model.ExistingImages = activity.Value?.Images ?? new();
        }

        private static List<ImageUploadDto> ToUploadDtos(IEnumerable<IFormFile> files)
            => files.Select(f => new ImageUploadDto(f.OpenReadStream(), f.FileName)).ToList();

        private static void DisposeUploads(IEnumerable<ImageUploadDto> uploads)
        {
            foreach (var upload in uploads)
                upload.Content.Dispose();
        }
    }
}