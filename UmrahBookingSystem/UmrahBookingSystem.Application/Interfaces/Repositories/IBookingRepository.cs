using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.Interfaces.Repositories
{
    public interface IBookingRepository : IGenericRepository<Booking, int>
    {
        Task<Dictionary<RoomType, int>> GetPackageRoomIdsAsync(int packageId, CancellationToken cancellationToken = default);
        Task<bool> TakeSeatsAsync(int packageId, int seatCount, CancellationToken cancellationToken = default);

        Task ReleaseExpiredHoldsAsync(int packageId, string userId, DateTimeOffset now, CancellationToken cancellationToken = default);

        Task<Booking?> GetByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken = default);

        Task<bool> HasActiveHoldAsync(string userId, CancellationToken cancellationToken = default);
    }
}