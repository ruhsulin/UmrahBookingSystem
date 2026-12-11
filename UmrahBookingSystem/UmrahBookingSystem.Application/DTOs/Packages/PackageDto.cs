namespace UmrahBookingSystem.Application.DTOs.Packages
{
    public class PackageDto
    {
        public int Id { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public DateTimeOffset DepartureAt { get; set; }
        public DateTimeOffset ReturnAt { get; set; }
        public int MaxPassenger { get; set; }
        public int AvailableSpots { get; set; }
        public decimal? LowestPrice { get; set; }
        public int HotelNights { get; set; }
        public int TripNights { get; set; }
        public bool NightsMismatch => HotelNights != TripNights;
    }
}