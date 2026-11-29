using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UmrahBookingSystem.Web.Areas.Admin.ViewModels.Activities
{
    public class CreateActivityViewModel
    {
        public string ActivityName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CityId { get; set; }
        public string StreetName { get; set; } = string.Empty;
        public string? DoorNumber { get; set; }
        public string? PostalCode { get; set; }
        public List<IFormFile> Images { get; set; } = new();

        [ValidateNever]
        public IEnumerable<SelectListItem> Cities { get; set; } = new List<SelectListItem>();
    }
}
