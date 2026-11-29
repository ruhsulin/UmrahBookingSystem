using UmrahBookingSystem.Application.DTOs.Common;

namespace UmrahBookingSystem.Application.DTOs.Activities
{
    public class CreateActivityDto
    {
        public string ActivityName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CityId { get; set; }
        public string StreetName { get; set; } = string.Empty;
        public string? DoorNumber { get; set; }
        public string? PostalCode { get; set; }
        public List<ImageUploadDto> Images { get; set; } = new();
    }
}
