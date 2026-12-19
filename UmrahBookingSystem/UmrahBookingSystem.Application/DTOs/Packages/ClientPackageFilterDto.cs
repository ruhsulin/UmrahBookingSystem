namespace UmrahBookingSystem.Application.DTOs.Packages
{
    public class ClientPackageFilterDto
    {
        public DateOnly? DepartureFrom { get; set; }   
        public DateOnly? DepartureTo { get; set; }   
        public decimal? MinPrice { get; set; }         // cheapest room, per person
        public decimal? MaxPrice { get; set; }
    }
}