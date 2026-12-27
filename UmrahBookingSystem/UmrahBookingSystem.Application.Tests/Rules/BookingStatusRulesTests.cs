using UmrahBookingSystem.Domain.Enums;
using UmrahBookingSystem.Domain.Rules;

namespace UmrahBookingSystem.Application.Tests.Rules
{
    public class BookingStatusRulesTests
    {
        [Theory]
        [InlineData(BookingStatus.Pending, BookingStatus.Confirmed)]
        [InlineData(BookingStatus.Pending, BookingStatus.Expired)]
        [InlineData(BookingStatus.Pending, BookingStatus.Cancelled)]
        [InlineData(BookingStatus.Expired, BookingStatus.Confirmed)]
        [InlineData(BookingStatus.Confirmed, BookingStatus.PaymentOverdue)]
        [InlineData(BookingStatus.Confirmed, BookingStatus.Cancelled)]
        [InlineData(BookingStatus.Confirmed, BookingStatus.Completed)]
        [InlineData(BookingStatus.PaymentOverdue, BookingStatus.Confirmed)]
        [InlineData(BookingStatus.PaymentOverdue, BookingStatus.Cancelled)]
        public void CanChange_AllowedChange_ReturnsTrue(BookingStatus from, BookingStatus to)
        {
            Assert.True(BookingStatusRules.CanChange(from, to));
        }

        // Tries all 36 pairs. Only the 9 above may be allowed, so the other 27 are refused.
        [Fact]
        public void CanChange_AllowsNothingElse()
        {
            var statuses = Enum.GetValues<BookingStatus>();
            var allowed = 0;

            foreach (var from in statuses)
                foreach (var to in statuses)
                    if (BookingStatusRules.CanChange(from, to))
                        allowed++;

            Assert.Equal(9, allowed);
        }
    }
}