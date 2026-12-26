using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using UmrahBookingSystem.Application.Interfaces.Services;

namespace UmrahBookingSystem.Infrastructure.BackgroundJobs
{
    // Wakes up every minute and calls the service. No booking logic here,
    // so Hangfire can call the same service method later
    public class ExpiredHoldReleaser : BackgroundService
    {
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ExpiredHoldReleaser> _logger;

        public ExpiredHoldReleaser(IServiceScopeFactory scopeFactory, ILogger<ExpiredHoldReleaser> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(Interval);

            // Once at startup, for holds that expired while the app was down, then every minute.
            do
            {
                await RunOnceAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }

        private async Task RunOnceAsync(CancellationToken stoppingToken)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

                var result = await bookingService.ReleaseExpiredHoldsAsync(stoppingToken);

                if (result.Released > 0)
                    _logger.LogInformation("Released {Count} expired hold(s).", result.Released);

                foreach (var failure in result.Failures)
                    _logger.LogError(failure.Error,
                        "Booking {BookingId}: hold not released. It is tried again next minute.", failure.BookingId);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                // For example SQL Server is down. An error that escapes here would stop the whole app.
                _logger.LogError(ex, "Releasing expired holds failed. It runs again next minute.");
            }
        }
    }
}