using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.DTOs.Bookings
{
    public class BookingRoomRequestDto
    {
        public RoomType RoomType { get; set; }
        public List<BookingTravellerDto> Travellers { get; set; } = new();
    }
}