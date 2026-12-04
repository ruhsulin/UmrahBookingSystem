namespace UmrahBookingSystem.Application.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        // Groups several SaveChangesAsync calls into one all-or-nothing unit.
        Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    }
}
