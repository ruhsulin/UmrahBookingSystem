using UmrahBookingSystem.Application.DTOs.Packages;

namespace UmrahBookingSystem.Web.Areas.Admin.ViewModels.Packages
{
    public class AdminPackageListViewModel
    {
        public string? Name { get; set; }
        public DateOnly? DepartureFrom { get; set; }
        public DateOnly? DepartureTo { get; set; }
        public PackageStatusFilter Status { get; set; }
        public bool NightsMismatchOnly { get; set; }

        public List<PackageDto> Packages { get; set; } = new();
        public List<string> Errors { get; set; } = new();

        public bool IsFiltered =>
            !string.IsNullOrWhiteSpace(Name) || DepartureFrom.HasValue || DepartureTo.HasValue
            || Status != PackageStatusFilter.All || NightsMismatchOnly;
    }
}