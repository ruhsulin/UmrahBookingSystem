using System.Linq.Expressions;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.Tests.Fakes
{
    public class FakeBookingRepository : IBookingRepository
    {
        public List<int> ExpiredIds { get; } = new();
        public int? FailingId { get; set; }
        public int? AlreadyPaidId { get; set; }

        public Task<List<int>> GetExpiredHoldIdsAsync(DateTimeOffset now, CancellationToken cancellationToken = default)
            => Task.FromResult(ExpiredIds.ToList());

        public Task<bool> ReleaseHoldAsync(int bookingId, CancellationToken cancellationToken = default)
        {
            if (bookingId == FailingId)
                throw new InvalidOperationException("test");

            return Task.FromResult(bookingId != AlreadyPaidId);
        }

        public Task<Dictionary<RoomType, int>> GetPackageRoomIdsAsync(int packageId, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> TakeSeatsAsync(int packageId, int seatCount, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task ReleaseExpiredHoldsAsync(int packageId, string userId, DateTimeOffset now, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<Booking?> GetByIdempotencyKeyAsync(string userId, Guid idempotencyKey, CancellationToken cancellationToken = default) => throw new NotImplementedException(); public Task<bool> HasActiveHoldAsync(string userId, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<Booking?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<IEnumerable<Booking>?> GetAllAsync(CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<IEnumerable<Booking>> FindAsync(Expression<Func<Booking, bool>> predicate, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<int> InsertAsync(Booking entity, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public void Update(Booking entity) => throw new NotImplementedException();
        public void Delete(Booking entity) => throw new NotImplementedException();
    }
}