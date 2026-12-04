using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.DTOs.Packages
{
    public class PackageRoomDto
    {
        public RoomType RoomType { get; set; }
        public decimal? PricePerPerson { get; set; }
    }
}