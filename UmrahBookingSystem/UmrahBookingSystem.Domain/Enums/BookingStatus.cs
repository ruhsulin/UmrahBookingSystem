namespace UmrahBookingSystem.Domain.Enums
{
    public enum BookingStatus
    {
        Pending,
        Confirmed,
        PaymentOverdue,
        Cancelled,
        Completed,
        Expired     // an unpaid hold that ran out
    }
}
