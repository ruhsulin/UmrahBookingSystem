namespace UmrahBookingSystem.Application.DTOs.Activities
{
    public class ActivityDto
    {
        public int Id { get; set; }
        public string ActivityName { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
    }
}
