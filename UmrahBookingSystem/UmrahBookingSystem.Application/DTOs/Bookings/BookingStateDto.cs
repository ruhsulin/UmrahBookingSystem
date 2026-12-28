using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.DTOs.Bookings
{
    public sealed record BookingStateDto(BookingStatus Status, int PackageId, int SeatCount);
}