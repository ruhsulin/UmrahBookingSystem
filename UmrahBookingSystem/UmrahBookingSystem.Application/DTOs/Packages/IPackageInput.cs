namespace UmrahBookingSystem.Application.DTOs.Packages
{
    // The fields create and edit share, so PackageService validates both with one method.
    public interface IPackageInput
    {
        string PackageName { get; }
        string Description { get; }
        DateTime? DepartureLocal { get; }
        DateTime? ReturnLocal { get; }
        string AirlineName { get; }
        string DepartureFlightNumber { get; }
        string ReturnFlightNumber { get; }
        string DepartureAirport { get; }
        string ArrivalAirport { get; }
        string? TransitAirport { get; }
        int? MaxPassenger { get; }
        int? BaggageAllowance { get; }
        decimal? InfantPrice { get; }
        List<PackageRoomDto> Rooms { get; }
        List<PackageHotelDto> Hotels { get; }
        List<int> ServiceIds { get; }
        List<int> ActivityIds { get; }
    }
}