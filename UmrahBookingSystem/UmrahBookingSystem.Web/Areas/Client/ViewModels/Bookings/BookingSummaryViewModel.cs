using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using UmrahBookingSystem.Application.DTOs.Bookings;

namespace UmrahBookingSystem.Web.Areas.Client.ViewModels.Bookings
{
    public class BookingSummaryViewModel : BookingFormViewModel
    {
        public Guid IdempotencyKey { get; set; }    // new per summary page

        [ValidateNever]
        public BookingQuoteDto Quote { get; set; } = null!;
    }
}