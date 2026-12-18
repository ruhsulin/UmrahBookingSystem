using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.DTOs.Bookings
{
    public class BookingQuoteDto
    {
        public int PackageId { get; set; }
        public string PackageName { get; set; } = null!;
        public DateTimeOffset DepartureAt { get; set; }
        public DateTimeOffset ReturnAt { get; set; }
        public List<BookingQuoteRoomDto> Rooms { get; set; } = new();
        public int SeatCount { get; set; }          // travellers who take a seat (no infants)
        public int InfantCount { get; set; }
        public decimal InfantPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal AmountDueNow { get; set; }   // deposit, or the total within 30 days
        public bool IsFullPayment { get; set; }
    }

    public class BookingQuoteRoomDto
    {
        public RoomType RoomType { get; set; }
        public decimal PricePerPerson { get; set; }
        public int TravellerCount { get; set; }     // beds used (no infants)
        public int InfantCount { get; set; }
    }
}