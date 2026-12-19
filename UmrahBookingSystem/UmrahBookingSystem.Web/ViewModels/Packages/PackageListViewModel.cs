using UmrahBookingSystem.Application.DTOs.Packages;

namespace UmrahBookingSystem.Web.ViewModels.Packages
{    public class PackageListViewModel
    {
        public DateOnly? DepartureFrom { get; set; }
        public DateOnly? DepartureTo { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public List<ClientPackageCardDto> Packages { get; set; } = new();
        public List<string> Errors { get; set; } = new();

        public bool IsFiltered =>
            DepartureFrom.HasValue || DepartureTo.HasValue || MinPrice.HasValue || MaxPrice.HasValue;
    }
}