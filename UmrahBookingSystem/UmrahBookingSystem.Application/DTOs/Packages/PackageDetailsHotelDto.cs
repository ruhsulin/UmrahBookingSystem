namespace UmrahBookingSystem.Application.DTOs.Packages
{
    public class PackageDetailsHotelDto
    {
        public string HotelName { get; set; } = string.Empty;
        public int Stars { get; set; }
        public string CityName { get; set; } = string.Empty;
        public int Nights { get; set; }
        public int StayOrder { get; set; }

        // Calculated in PackageService (UBS-112 rule), not loaded from the database.
        public DateOnly CheckIn { get; set; }
        public DateOnly CheckOut { get; set; }
    }
}