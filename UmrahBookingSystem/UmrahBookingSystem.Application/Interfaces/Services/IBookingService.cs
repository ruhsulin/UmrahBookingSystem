using UmrahBookingSystem.Application.Common.Results;
using UmrahBookingSystem.Application.DTOs.Bookings;

namespace UmrahBookingSystem.Application.Interfaces.Services
{
    public interface IBookingService
    {
        // Checks every booking rule and calculates the price; saves nothing.
        Task<Result<BookingQuoteDto>> QuoteAsync(QuoteBookingDto dto, CancellationToken cancellationToken = default);
    }
}