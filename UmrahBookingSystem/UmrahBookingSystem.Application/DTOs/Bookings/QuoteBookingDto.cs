namespace UmrahBookingSystem.Application.DTOs.Bookings
{
    public class QuoteBookingDto
    {
        public int PackageId { get; set; }
        public List<BookingRoomRequestDto> Rooms { get; set; } = new();
        public bool TermsAccepted { get; set; }
    }
}