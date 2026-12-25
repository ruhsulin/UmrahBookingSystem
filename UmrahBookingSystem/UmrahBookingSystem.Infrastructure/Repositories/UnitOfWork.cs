using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using UmrahBookingSystem.Application.Common.Exceptions;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Infrastructure.Persistence.Context;

namespace UmrahBookingSystem.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        // SQL Server: 2601 = duplicate key in a unique index, 2627 = unique constraint.
        private const int UniqueIndexViolation = 2601;
        private const int UniqueConstraintViolation = 2627;

        private readonly AppDbContext _dbContext;

        public UnitOfWork(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // No row had the old Version anymore: someone else saved first.
                throw new ConcurrencyConflictException(ex);
            }

            catch (DbUpdateException ex) when (ex.InnerException is SqlException
            { Number: UniqueIndexViolation or UniqueConstraintViolation })
            {
                // Translated: the original error stays as InnerException for the log.
                throw new UniqueConstraintException(ex);
            }
        }

        public async Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            return new EfTransaction(transaction);
        }

        // Wraps EF Core's transaction; disposing without commit rolls back.
        private sealed class EfTransaction : ITransaction
        {
            private readonly IDbContextTransaction _transaction;

            public EfTransaction(IDbContextTransaction transaction)
            {
                _transaction = transaction;
            }

            public Task CommitAsync(CancellationToken cancellationToken = default)
                => _transaction.CommitAsync(cancellationToken);

            public ValueTask DisposeAsync() => _transaction.DisposeAsync();
        }
    }
}