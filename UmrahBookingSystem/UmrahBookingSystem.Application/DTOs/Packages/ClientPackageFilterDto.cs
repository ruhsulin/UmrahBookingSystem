namespace UmrahBookingSystem.Application.DTOs.Packages
{
    public class ClientPackageFilterDto
    {
        public int? DepartureYear { get; set; }
        public int? DepartureMonth { get; set; }   // 1-12, only together with DepartureYear
        public decimal? MinPrice { get; set; }     // cheapest room, per person
        public decimal? MaxPrice { get; set; }
    }
}