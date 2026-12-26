using UmrahBookingSystem.Application.Services;
using UmrahBookingSystem.Application.Tests.Fakes;
using UmrahBookingSystem.Application.Common.Errors;
using UmrahBookingSystem.Application.DTOs.Bookings;
using UmrahBookingSystem.Application.Services;
using UmrahBookingSystem.Application.Tests.Fakes;
using UmrahBookingSystem.Domain.Entities;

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

        [Fact]
        public async Task CreateAsync_SameClientSameKey_ReturnsTheFirstBooking()
        {
            var key = Guid.NewGuid();
            _bookings.Saved.Add(new Booking { Id = 1, UserId = "alba", IdempotencyKey = key });

            var result = await _service.CreateAsync(new CreateBookingDto { IdempotencyKey = key }, "alba");

            Assert.Equal(1, result.Value!.Id);
            Assert.Equal(0, _unitOfWork.SaveCount);   // the double click saves nothing new
        }

        [Fact]
        public async Task CreateAsync_KeyOfAnotherClient_NeverReturnsThatBooking()
        {
            var albasKey = Guid.NewGuid();
            _bookings.Saved.Add(new Booking { Id = 1, UserId = "alba", IdempotencyKey = albasKey });
            _bookings.Saved.Add(new Booking { Id = 2, UserId = "besa", IdempotencyKey = Guid.NewGuid() });

            var result = await _service.CreateAsync(new CreateBookingDto { IdempotencyKey = albasKey }, "besa");

            // Besa has her own hold, so she gets that message, not Alba's booking.
            Assert.Contains(BookingErrors.ActiveHoldExists, result.Errors);
        }
    }
}