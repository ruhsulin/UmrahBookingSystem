using UmrahBookingSystem.Domain.Common;
using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Domain.Entities
{
    public class BookingRoom : BaseEntity
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int PackageRoomId { get; set; }
        public RoomType RoomType { get; set; }          // snapshot: room type at booking time
        public decimal PricePerPerson { get; set; }     // snapshot: price at booking time


        // Navigation properties
        public Booking Booking { get; set; } = null!;
        public PackageRoom PackageRoom { get; set; } = null!;
        public ICollection<Passenger> Passengers { get; set; } = new List<Passenger>();
    }
}
