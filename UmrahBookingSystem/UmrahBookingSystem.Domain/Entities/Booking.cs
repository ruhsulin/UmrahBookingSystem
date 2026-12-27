using UmrahBookingSystem.Domain.Common;

using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Domain.Entities
{
    public class Booking : BaseEntity, IEntity<int>
    {
        public int Id { get; set; }
        public string Reference { get; set; } = null!;
        public int SeatCount { get; set; } // seats taken from the package; infants take none
        public decimal TotalPrice { get; set; }
        public decimal? InfantPrice { get; set; }
        public Guid IdempotencyKey { get; set; } // same form sent twice = one booking
        public DateTimeOffset? HoldExpiresAt { get; set; }
        public string UserId { get; set; } = null!;
        public int PackageId { get; set; }
        public BookingStatus Status { get; private set; } = BookingStatus.Pending; // new bookings start as pending
        public DateTime TermsAcceptedAt { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;
        public Package Package { get; set; } = null!;

        public ICollection<Passenger> Passengers { get; set; } = new List<Passenger>();
        public ICollection<BookingRoom> BookingRooms { get; set; } = new List<BookingRoom>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
