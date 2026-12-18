using Microsoft.EntityFrameworkCore;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Domain.Enums;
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

        public async Task ReleaseExpiredHoldsAsync(int packageId, string userId, DateTimeOffset now, CancellationToken cancellationToken = default)
        {
            var expired = await _dbSet.AsNoTracking()
                .Where(b => b.Status == BookingStatus.Pending && b.HoldExpiresAt <= now
                         && (b.PackageId == packageId || b.UserId == userId))
                .Select(b => new { b.Id, b.PackageId, b.SeatCount })
                .ToListAsync(cancellationToken);

            foreach (var hold in expired)
            {
                var marked = await _dbSet
                    .Where(b => b.Id == hold.Id && b.Status == BookingStatus.Pending)
                    .ExecuteUpdateAsync(s => s.SetProperty(b => b.Status, BookingStatus.Expired), cancellationToken);

                if (marked == 1)
                    await _dbContext.Packages
                        .Where(p => p.Id == hold.PackageId)
                        .ExecuteUpdateAsync(s => s.SetProperty(p => p.AvailableSpots, p => p.AvailableSpots + hold.SeatCount),
                            cancellationToken);
            }
        }

        public Task<Booking?> GetByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken = default)
            => _dbSet.AsNoTracking().FirstOrDefaultAsync(b => b.IdempotencyKey == idempotencyKey, cancellationToken);

        public Task<bool> HasActiveHoldAsync(string userId, CancellationToken cancellationToken = default)
            => _dbSet.AnyAsync(b => b.UserId == userId && b.Status == BookingStatus.Pending, cancellationToken);

        public Task<Dictionary<RoomType, int>> GetPackageRoomIdsAsync(int packageId, CancellationToken cancellationToken = default)
            => _dbContext.Set<PackageRoom>()
                         .Where(r => r.PackageId == packageId)
                         .ToDictionaryAsync(r => r.RoomType, r => r.Id, cancellationToken);
    }
}