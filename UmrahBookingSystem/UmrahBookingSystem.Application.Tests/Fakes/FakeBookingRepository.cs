using System.Linq.Expressions;
using UmrahBookingSystem.Application.DTOs.Bookings;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.Tests.Fakes
{
    // Bookings in memory instead of a database.
    public class FakeBookingRepository : IBookingRepository
    {
        // For the release tests: which holds are expired, which one fails, which one is already paid.
        public List<int> ExpiredIds { get; } = new();
        public int? FailingId { get; set; }
        public int? AlreadyPaidId { get; set; }

        // For the double-click tests: bookings that already exist.
        public List<Booking> Saved { get; } = new();

        // For the confirm tests: the state of each booking, and the free seats of the package.
        public Dictionary<int, BookingStateDto> States { get; } = new();
        public int FreeSeats { get; set; }

        public Task<BookingStateDto?> GetStateAsync(int bookingId, CancellationToken cancellationToken = default)
            => Task.FromResult(States.GetValueOrDefault(bookingId));

        public Task<bool> ChangeStatusAsync(int bookingId, BookingStatus from, BookingStatus to, CancellationToken cancellationToken = default)
        {
            if (!States.TryGetValue(bookingId, out var state) || state.Status != from)
                return Task.FromResult(false);

            States[bookingId] = state with { Status = to };
            return Task.FromResult(true);
        }

        public Task<bool> TakeSeatsAsync(int packageId, int seatCount, CancellationToken cancellationToken = default)
        {
            if (FreeSeats < seatCount)
                return Task.FromResult(false);

            FreeSeats -= seatCount;
            return Task.FromResult(true);
        }

        public Task<List<int>> GetExpiredHoldIdsAsync(DateTimeOffset now, CancellationToken cancellationToken = default)
            => Task.FromResult(ExpiredIds.ToList());

        public Task<bool> ReleaseHoldAsync(int bookingId, CancellationToken cancellationToken = default)
        {
            if (bookingId == FailingId)
                throw new InvalidOperationException("test");

            return Task.FromResult(bookingId != AlreadyPaidId);
        }

        public Task<Booking?> GetByIdempotencyKeyAsync(string userId, Guid idempotencyKey, CancellationToken cancellationToken = default)
            => Task.FromResult(Saved.FirstOrDefault(b => b.UserId == userId && b.IdempotencyKey == idempotencyKey));

        public Task<bool> HasActiveHoldAsync(string userId, CancellationToken cancellationToken = default)
            => Task.FromResult(Saved.Any(b => b.UserId == userId && b.Status == BookingStatus.Pending));

        public Task ReleaseExpiredHoldsAsync(int packageId, string userId, DateTimeOffset now, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        // Not used by these tests.
        public Task<Dictionary<RoomType, int>> GetPackageRoomIdsAsync(int packageId, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<Booking?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<IEnumerable<Booking>?> GetAllAsync(CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<IEnumerable<Booking>> FindAsync(Expression<Func<Booking, bool>> predicate, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<int> InsertAsync(Booking entity, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public void Update(Booking entity) => throw new NotImplementedException();
        public void Delete(Booking entity) => throw new NotImplementedException();
    }
}