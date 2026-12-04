namespace UmrahBookingSystem.Web.Areas.Admin.ViewModels.Packages
{
    public class DeletePackageViewModel
    {
        public int Id { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public DateTimeOffset DepartureAt { get; set; }
        public DateTime? DepartureLocal { get; set; }
    }
}