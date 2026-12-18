namespace UmrahBookingSystem.Application.DTOs.Bookings
{
    public class BookingHoldDto
    {
        public int Id { get; set; }
        public string Reference { get; set; } = null!;
        public DateTimeOffset HoldExpiresAt { get; set; }
    }
}