using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.DTOs.Bookings
{
    public class BookingHoldDto
    {
        public int Id { get; set; }
        public string Reference { get; set; } = null!;
        public BookingStatus Status { get; set; }
        public DateTimeOffset? HoldExpiresAt { get; set; }
    }
}