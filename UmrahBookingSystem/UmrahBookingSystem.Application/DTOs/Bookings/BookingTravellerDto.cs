using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.DTOs.Bookings
{
    public class BookingTravellerDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
    }
}