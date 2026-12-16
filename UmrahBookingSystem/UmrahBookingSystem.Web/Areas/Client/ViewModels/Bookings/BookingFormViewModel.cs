using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using UmrahBookingSystem.Application.DTOs.Bookings;
using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Web.Areas.Client.ViewModels.Bookings
{
    public class BookingFormViewModel
    {
        public int PackageId { get; set; }
        public List<BookingRoomFormViewModel> Rooms { get; set; } = new();
        public bool TermsAccepted { get; set; }

        [ValidateNever]
        public string PackageName { get; set; } = string.Empty;
        [ValidateNever]
        public IEnumerable<SelectListItem> RoomTypeOptions { get; set; } = new List<SelectListItem>();
    }

    public class BookingRoomFormViewModel
    {
        public RoomType? RoomType { get; set; }     // null = this room block is not used
        public List<BookingTravellerDto> Travellers { get; set; } = new();
    }
}