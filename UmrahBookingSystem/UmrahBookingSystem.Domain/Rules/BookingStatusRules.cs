using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Domain.Rules
{
    // Which status a booking can get next.
    public static class BookingStatusRules
    {
        public static bool CanChange(BookingStatus from, BookingStatus to) => from switch
        {
            BookingStatus.Pending => to is BookingStatus.Confirmed or BookingStatus.Expired or BookingStatus.Cancelled,
            BookingStatus.Expired => to is BookingStatus.Confirmed,     //  paid in time, the message came late
            BookingStatus.Confirmed => to is BookingStatus.PaymentOverdue or BookingStatus.Cancelled or BookingStatus.Completed,
            BookingStatus.PaymentOverdue => to is BookingStatus.Confirmed or BookingStatus.Cancelled,
            _ => false      // Cancelled and Completed are final
        };
    }
}