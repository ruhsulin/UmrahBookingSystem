using UmrahBookingSystem.Domain.Common;
using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Domain.Entities
{
    public class Passenger : BaseEntity
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? PassportNumber { get; set; }
        public DateTime? PassportExpiryDate { get; set; }
        public string? PassportCountryCode { get; set; }
        public string? PassportDocumentKey { get; set; }
        public string? PhotoDocumentKey { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public string? VerificationNote { get; set; }
        public int? GuardianId { get; set; }
        public int BookingId { get; set; }
        public int BookingRoomId { get; set; }          // the room this traveller sleeps in; an infant uses the guardian's room


        public Passenger? Guardian { get; set; } 
        public Booking Booking { get; set; } = null!;
        public BookingRoom BookingRoom { get; set; } = null!;

        public ICollection<Passenger> Dependents { get; set; } = new List<Passenger>();

    }
}
