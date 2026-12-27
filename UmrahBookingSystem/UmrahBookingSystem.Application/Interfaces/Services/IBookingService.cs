using UmrahBookingSystem.Application.Common.Results;
using UmrahBookingSystem.Application.DTOs.Bookings;

namespace UmrahBookingSystem.Application.Interfaces.Services
{
    public interface IBookingService
    {
        // Checks every booking rule and calculates the price; saves nothing.
        Task<Result<BookingQuoteDto>> QuoteAsync(QuoteBookingDto dto, CancellationToken cancellationToken = default);

        // Re-checks every rule, takes the seats and saves a Pending booking with a 10-minute hold.
        Task<Result<BookingHoldDto>> CreateAsync(CreateBookingDto dto, string userId, CancellationToken cancellationToken = default);

        // The client's own booking only; another client's Id gives NotFound.
        Task<Result<BookingHoldDto>> GetHoldAsync(int id, string userId, CancellationToken cancellationToken = default);

        // Called when the payment arrived. Gives back the booking's Id.
        Task<Result<int>> ConfirmAsync(int bookingId, CancellationToken cancellationToken = default);

        // Gives the seats of every expired hold back. Called by the background job.
        Task<HoldReleaseDto> ReleaseExpiredHoldsAsync(CancellationToken cancellationToken = default);
    }
}