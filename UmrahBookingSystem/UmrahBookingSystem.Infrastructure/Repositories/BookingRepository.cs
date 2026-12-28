using Microsoft.EntityFrameworkCore;
using UmrahBookingSystem.Application.DTOs.Bookings;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Domain.Enums;
using UmrahBookingSystem.Domain.Rules;
using UmrahBookingSystem.Infrastructure.Persistence.Context;

namespace UmrahBookingSystem.Infrastructure.Repositories
{
    public class BookingRepository : GenericRepository<Booking, int>, IBookingRepository
    {
        public BookingRepository(AppDbContext context) : base(context) { }

        // Check and change in one statement: two clients can't both take the last seat.
        public async Task<bool> TakeSeatsAsync(int packageId, int seatCount, CancellationToken cancellationToken = default)
        {
            var updated = await _dbContext.Packages
                .Where(p => p.Id == packageId && p.AvailableSpots >= seatCount)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.AvailableSpots, p => p.AvailableSpots - seatCount),
                    cancellationToken);

            return updated == 1;
        }

        // When a client books: only this package's holds and the client's own.
        public async Task ReleaseExpiredHoldsAsync(int packageId, string userId, DateTimeOffset now, CancellationToken cancellationToken = default)
        {
            var expiredIds = await _dbSet
                .Where(b => b.Status == BookingStatus.Pending && b.HoldExpiresAt <= now
                         && (b.PackageId == packageId || b.UserId == userId))
                .Select(b => b.Id)
                .ToListAsync(cancellationToken);

            foreach (var id in expiredIds)
                await ReleaseHoldAsync(id, cancellationToken);
        }

        public Task<List<int>> GetExpiredHoldIdsAsync(DateTimeOffset now, CancellationToken cancellationToken = default)
            => _dbSet
                .Where(b => b.Status == BookingStatus.Pending && b.HoldExpiresAt <= now)
                .Select(b => b.Id)
                .ToListAsync(cancellationToken);

        // Only a Pending hold is released.
        public async Task<bool> ReleaseHoldAsync(int bookingId, CancellationToken cancellationToken = default)
        {
            if (!await ChangeStatusAsync(bookingId, BookingStatus.Pending, BookingStatus.Expired, cancellationToken))
                return false;

            var hold = await _dbSet
                .Where(b => b.Id == bookingId)
                .Select(b => new { b.PackageId, b.SeatCount })
                .SingleAsync(cancellationToken);

            await _dbContext.Packages
                .Where(p => p.Id == hold.PackageId)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.AvailableSpots, p => p.AvailableSpots + hold.SeatCount),
                    cancellationToken);

            return true;
        }

        // Change the booking status..
        public async Task<bool> ChangeStatusAsync(int bookingId, BookingStatus from, BookingStatus to, CancellationToken cancellationToken = default)
        {
            if (!BookingStatusRules.CanChange(from, to))
                throw new InvalidOperationException($"A booking can't change from {from} to {to}.");

            var changed = await _dbSet
                .Where(b => b.Id == bookingId && b.Status == from)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(b => b.Status, to)
                    .SetProperty(b => b.UpdatedAt, DateTime.UtcNow),
                    cancellationToken);

            return changed == 1;
        }

        public Task<BookingStateDto?> GetStateAsync(int bookingId, CancellationToken cancellationToken = default)
    => _dbSet
        .Where(b => b.Id == bookingId)
        .Select(b => new BookingStateDto(b.Status, b.PackageId, b.SeatCount))
        .FirstOrDefaultAsync(cancellationToken);

        public Task<Booking?> GetByIdempotencyKeyAsync(string userId, Guid idempotencyKey, CancellationToken cancellationToken = default)
            => _dbSet.AsNoTracking().FirstOrDefaultAsync(
                b => b.UserId == userId && b.IdempotencyKey == idempotencyKey, cancellationToken);
       
        public Task<bool> HasActiveHoldAsync(string userId, CancellationToken cancellationToken = default)
            => _dbSet.AnyAsync(b => b.UserId == userId && b.Status == BookingStatus.Pending, cancellationToken);

        public Task<Dictionary<RoomType, int>> GetPackageRoomIdsAsync(int packageId, CancellationToken cancellationToken = default)
            => _dbContext.Set<PackageRoom>()
                         .Where(r => r.PackageId == packageId)
                         .ToDictionaryAsync(r => r.RoomType, r => r.Id, cancellationToken);
    }
}