namespace UmrahBookingSystem.Application.DTOs.Packages
{
    public class PackageDetailsDto
    {
        public int Id { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CoverImageUrl { get; set; } = string.Empty;
        public DateTimeOffset DepartureAt { get; set; }
        public DateTimeOffset ReturnAt { get; set; }
        public string AirlineName { get; set; } = string.Empty;
        public string DepartureFlightNumber { get; set; } = string.Empty;
        public string ReturnFlightNumber { get; set; } = string.Empty;
        public string DepartureAirport { get; set; } = string.Empty;
        public string ArrivalAirport { get; set; } = string.Empty;
        public string? TransitAirport { get; set; }
        public int MaxPassenger { get; set; }
        public int AvailableSpots { get; set; }
        public int BaggageAllowance { get; set; }
        public decimal? InfantPrice { get; set; }
        public int HotelNights { get; set; }
        public int TripNights { get; set; }
        public bool NightsMismatch => HotelNights != TripNights;
        public bool IsDeparted { get; set; }
        public bool IsSoldOut => AvailableSpots <= 0;

        public List<PackageDetailsHotelDto> Hotels { get; set; } = new();
        public List<PackageRoomDto> Rooms { get; set; } = new();
        public List<string> ServiceNames { get; set; } = new();
        public List<PackageDetailsActivityDto> Activities { get; set; } = new();
    }
}