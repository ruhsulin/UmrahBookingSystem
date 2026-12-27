using UmrahBookingSystem.Application.DTOs.Bookings;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Application.Interfaces.Repositories
{
    public interface IBookingRepository : IGenericRepository<Booking, int>
    {
        Task<Dictionary<RoomType, int>> GetPackageRoomIdsAsync(int packageId, CancellationToken cancellationToken = default);
        Task<bool> TakeSeatsAsync(int packageId, int seatCount, CancellationToken cancellationToken = default);

        Task ReleaseExpiredHoldsAsync(int packageId, string userId, DateTimeOffset now, CancellationToken cancellationToken = default);

        // All holds whose 10 minutes are over, for every package.
        Task<List<int>> GetExpiredHoldIdsAsync(DateTimeOffset now, CancellationToken cancellationToken = default);

        // Changes the status only if the booking still has the old one.
        // False if something else changed it first.
        Task<bool> ChangeStatusAsync(int bookingId, BookingStatus from, BookingStatus to, CancellationToken cancellationToken = default);

        // The booking's current status, its package and its seats.
        Task<BookingStateDto?> GetStateAsync(int bookingId, CancellationToken cancellationToken = default);

        // Marks one hold Expired and gives its seats back. False when it was no longer Pending.
        Task<bool> ReleaseHoldAsync(int bookingId, CancellationToken cancellationToken = default);

        // Only the client's own booking.
        Task<Booking?> GetByIdempotencyKeyAsync(string userId, Guid idempotencyKey, CancellationToken cancellationToken = default);
       
        Task<bool> HasActiveHoldAsync(string userId, CancellationToken cancellationToken = default);
    }
}