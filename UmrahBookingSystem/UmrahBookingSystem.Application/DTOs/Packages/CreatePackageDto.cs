using UmrahBookingSystem.Application.DTOs.Common;

namespace UmrahBookingSystem.Application.DTOs.Packages
{
    public class CreatePackageDto : IPackageInput
    {
        public string PackageName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ImageUploadDto? CoverImage { get; set; }

        // Wall-clock times as typed: departure in the business zone, return in Saudi time.
        public DateTime? DepartureLocal { get; set; }
        public DateTime? ReturnLocal { get; set; }

        public string AirlineName { get; set; } = string.Empty;
        public string DepartureFlightNumber { get; set; } = string.Empty;
        public string ReturnFlightNumber { get; set; } = string.Empty;
        public string DepartureAirport { get; set; } = string.Empty;
        public string ArrivalAirport { get; set; } = string.Empty;
        public string? TransitAirport { get; set; }

        public int? MaxPassenger { get; set; }
        public int? BaggageAllowance { get; set; }
        public decimal? InfantPrice { get; set; }

        public List<PackageRoomDto> Rooms { get; set; } = new();
        public List<PackageHotelDto> Hotels { get; set; } = new();
        public List<int> ServiceIds { get; set; } = new();
        public List<int> ActivityIds { get; set; } = new();
    }
}