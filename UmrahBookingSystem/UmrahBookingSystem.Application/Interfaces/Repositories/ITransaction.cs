namespace UmrahBookingSystem.Application.Interfaces.Repositories
{
    public interface ITransaction : IAsyncDisposable
    {
        Task CommitAsync(CancellationToken cancellationToken = default);
    }
}
