using UmrahBookingSystem.Application.Common.Errors;
using UmrahBookingSystem.Application.Services;
using UmrahBookingSystem.Application.Tests.Fakes;
using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.Tests.Services
{
    public class BookingConfirmTests
    {
        private readonly FakeBookingRepository _bookings = new();
        private readonly FakeUnitOfWork _unitOfWork = new();
        private readonly BookingService _service;

        public BookingConfirmTests()
        {
            // null!: confirming never uses the package service.
            _service = new BookingService(null!, new FakeBusinessClock(), _bookings, _unitOfWork);
        }

        [Fact]
        public async Task ConfirmAsync_PaidInTime_ConfirmsWithoutTakingSeatsAgain()
        {
            AlbasBooking(BookingStatus.Pending, freeSeats: 5);

            var result = await _service.ConfirmAsync(1);

            Assert.True(result.IsSuccess);
            Assert.Equal(BookingStatus.Confirmed, _bookings.States[1].Status);
            Assert.Equal(5, _bookings.FreeSeats);
            Assert.True(_unitOfWork.Committed);
        }

        [Fact]
        public async Task ConfirmAsync_MessageLateSeatsFree_ConfirmsAndTakesTheSeats()
        {
            AlbasBooking(BookingStatus.Expired, freeSeats: 5);

            var result = await _service.ConfirmAsync(1);

            Assert.True(result.IsSuccess);
            Assert.Equal(BookingStatus.Confirmed, _bookings.States[1].Status);
            Assert.Equal(3, _bookings.FreeSeats);
            Assert.True(_unitOfWork.Committed);
        }

        [Fact]
        public async Task ConfirmAsync_MessageLateSeatsGone_IsRefused()
        {
            AlbasBooking(BookingStatus.Expired, freeSeats: 1);

            var result = await _service.ConfirmAsync(1);

            Assert.Contains(BookingErrors.NotEnoughSeats, result.Errors);
            Assert.False(_unitOfWork.Committed);   // no commit = the database undoes everything
        }

        [Fact]
        public async Task ConfirmAsync_SameMessageTwice_TakesTheSeatsOnce()
        {
            AlbasBooking(BookingStatus.Expired, freeSeats: 5);

            await _service.ConfirmAsync(1);
            var second = await _service.ConfirmAsync(1);

            Assert.True(second.IsSuccess);
            Assert.Equal(3, _bookings.FreeSeats);
        }

        [Theory]
        [InlineData(BookingStatus.Cancelled)]
        [InlineData(BookingStatus.PaymentOverdue)]
        [InlineData(BookingStatus.Completed)]
        public async Task ConfirmAsync_AnyOtherStatus_IsRefused(BookingStatus status)
        {
            AlbasBooking(status, freeSeats: 5);

            var result = await _service.ConfirmAsync(1);

            Assert.Contains(BookingErrors.CannotConfirm, result.Errors);
            Assert.False(_unitOfWork.Committed);
        }

        [Fact]
        public async Task ConfirmAsync_UnknownBooking_ReturnsNotFound()
        {
            var result = await _service.ConfirmAsync(99);

            Assert.Contains(BookingErrors.BookingNotFound, result.Errors);
        }

        // Booking 1, for 2 seats.
        private void AlbasBooking(BookingStatus status, int freeSeats)
        {
            _bookings.States[1] = new(status, PackageId: 7, SeatCount: 2);
            _bookings.FreeSeats = freeSeats;
        }
    }
}