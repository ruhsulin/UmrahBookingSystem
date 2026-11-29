namespace UmrahBookingSystem.Application.DTOs.Activities
{
    public class UpdateActivityDto
    {
        public int Id { get; set; }
        public string ActivityName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CityId { get; set; }
        public string StreetName { get; set; } = string.Empty;
        public string? DoorNumber { get; set; }
        public string? PostalCode { get; set; }
        public List<ActivityImageDto> Images { get; set; } = new();
    }
}
