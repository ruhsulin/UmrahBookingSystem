namespace UmrahBookingSystem.Application.DTOs.Bookings
{
    public class CreateBookingDto : QuoteBookingDto
    {
        public Guid IdempotencyKey { get; set; }
    }
}