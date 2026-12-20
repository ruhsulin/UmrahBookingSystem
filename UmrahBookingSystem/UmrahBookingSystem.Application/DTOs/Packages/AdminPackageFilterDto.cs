namespace UmrahBookingSystem.Application.DTOs.Packages
{
    public class AdminPackageFilterDto
    {
        public string? Name { get; set; }                 
        public DateOnly? DepartureFrom { get; set; }      
        public DateOnly? DepartureTo { get; set; }         // business date, included (the whole day)
        public PackageStatusFilter Status { get; set; } = PackageStatusFilter.All;
        public bool NightsMismatchOnly { get; set; }
    }
}