using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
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
            catch (DbUpdateException ex) when (ex.InnerException is SqlException
            { Number: UniqueIndexViolation or UniqueConstraintViolation })
            {
                // Translated: the original error stays as InnerException for the log.
                throw new UniqueConstraintException(ex);
            }
        }
    }
}