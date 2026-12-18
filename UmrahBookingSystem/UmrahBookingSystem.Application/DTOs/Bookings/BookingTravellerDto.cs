using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.DTOs.Bookings
{
    public class BookingTravellerDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }

        // Infants only: index of the chosen adult in this room's Travellers list.
        public int? TravelsWith { get; set; }
    }
}