namespace UmrahBookingSystem.Application.DTOs.Packages
{
    public class ClientPackageStayDto
    {
        public string CityName { get; set; } = string.Empty;
        public string HotelName { get; set; } = string.Empty;
        public int Stars { get; set; }
        public int Nights { get; set; }
    }
}