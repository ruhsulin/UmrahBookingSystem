using UmrahBookingSystem.Application.Services;
using UmrahBookingSystem.Application.Tests.Fakes;

namespace UmrahBookingSystem.Application.Tests.Services
{
    public class BookingServiceTests
    {
        private readonly FakeBookingRepository _bookings = new();
        private readonly FakeUnitOfWork _unitOfWork = new();
        private readonly BookingService _service;

        public BookingServiceTests()
        {
            // null!: releasing holds never uses the package service.
            _service = new BookingService(null!, new FakeBusinessClock(), _bookings, _unitOfWork);
        }

        [Fact]
        public async Task ReleaseExpiredHoldsAsync_TwoExpiredHolds_ReleasesBoth()
        {
            _bookings.ExpiredIds.AddRange([1, 2]);

            var result = await _service.ReleaseExpiredHoldsAsync();

            Assert.Equal(2, result.Released);
            Assert.Empty(result.Failures);
        }

        [Fact]
        public async Task ReleaseExpiredHoldsAsync_OneHoldFails_TheOthersAreStillReleased()
        {
            _bookings.ExpiredIds.AddRange([1, 2, 3]);
            _bookings.FailingId = 2;

            var result = await _service.ReleaseExpiredHoldsAsync();

            Assert.Equal(2, result.Released);
            Assert.Equal(2, _unitOfWork.CommitCount);   // holds 1 and 3, each in its own transaction
            Assert.Equal(2, Assert.Single(result.Failures).BookingId);
        }

        [Fact]
        public async Task ReleaseExpiredHoldsAsync_HoldWasJustPaid_IsNotCounted()
        {
            _bookings.ExpiredIds.Add(1);
            _bookings.AlreadyPaidId = 1;

            var result = await _service.ReleaseExpiredHoldsAsync();

            Assert.Equal(0, result.Released);
            Assert.Empty(result.Failures);
        }
    }
}