using System.Linq.Expressions;
using UmrahBookingSystem.Application.Common.Exceptions;
using UmrahBookingSystem.Application.Common.Results;
using UmrahBookingSystem.Application.DTOs.Packages;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Application.Interfaces.Services;
using UmrahBookingSystem.Domain.Common;
using UmrahBookingSystem.Domain.Entities;

namespace UmrahBookingSystem.Application.Tests.Fakes
{
    // Holds one package in memory instead of a database.
    public class FakePackageRepository : IPackageRepository
    {
        public Package? Package { get; set; }
        public bool SeatsAreStillFree { get; set; } = true;   // the answer of ChangeCapacityAsync

        public Task<Package?> GetForEditAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult(Package);

        public Task<bool> ChangeCapacityAsync(int packageId, int newCapacity, CancellationToken cancellationToken = default)
            => Task.FromResult(SeatsAreStillFree);

        public Task<bool> HasBookingsAsync(int packageId, CancellationToken cancellationToken = default)
            => Task.FromResult(false);

        // Every hotel, service and activity on the form exists.
        public Task<bool> AllExistAsync<TEntity>(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default)
            where TEntity : class, IEntity<int>
            => Task.FromResult(true);

        public void RemoveLinks<TLink>(IEnumerable<TLink> links) where TLink : BaseEntity { }
        public void DeleteWithDetails(Package package) { }

        // Not used by these tests.
        public Task<List<PackageDto>> GetAdminListAsync(DateTimeOffset now, string? name, DateTimeOffset? departureFrom,
            DateTimeOffset? departureTo, PackageStatusFilter status, bool nightsMismatchOnly,
            CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<List<ClientPackageCardDto>> GetClientListAsync(DateTimeOffset now, DateTimeOffset? departureFrom,
            DateTimeOffset? departureTo, decimal? minPrice, decimal? maxPrice,
            CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<PackageDetailsDto?> GetDetailsAsync(int id, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<Package?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<IEnumerable<Package>?> GetAllAsync(CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<IEnumerable<Package>> FindAsync(Expression<Func<Package, bool>> predicate, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<int> InsertAsync(Package entity, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public void Update(Package entity) => throw new NotImplementedException();
        public void Delete(Package entity) => throw new NotImplementedException();
    }

    // Counts the saves, and can play "another admin saved first".
    public class FakeUnitOfWork : IUnitOfWork
    {
        public bool AnotherAdminSavesFirst { get; set; }
        public int SaveCount { get; private set; }
        public int CommitCount { get; private set; }
        public bool Committed => CommitCount > 0;

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            if (AnotherAdminSavesFirst)
                throw new ConcurrencyConflictException(new Exception("test"));

            SaveCount++;
            return Task.FromResult(1);
        }

        public Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<ITransaction>(new FakeTransaction(this));

        private sealed class FakeTransaction(FakeUnitOfWork owner) : ITransaction
        {
            public Task CommitAsync(CancellationToken cancellationToken = default)
            {
                owner.CommitCount++;
                return Task.CompletedTask;
            }

            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }
    }

    // Remembers which files were deleted, without touching the disk.
    public class FakeFileStorage : IFileStorageService
    {
        public List<string> Deleted { get; } = new();

        public Task<Result<string>> SaveAsync(Stream content, string originalFileName, string folder,
            CancellationToken cancellationToken = default)
            => Task.FromResult(Result<string>.Success(originalFileName));

        public Task<Result<bool>> DeleteAsync(string fileUrl, CancellationToken cancellationToken = default)
        {
            Deleted.Add(fileUrl);
            return Task.FromResult(Result<bool>.Success(true));
        }
    }

    // Always 1 January 2027, 12:00, so a test gives the same result every day.
    public class FakeBusinessClock : IBusinessClock
    {
        public DateTimeOffset Now => new(2027, 1, 1, 12, 0, 0, TimeSpan.FromHours(1));
        public DateOnly Today => DateOnly.FromDateTime(Now.DateTime);
        public DateTimeOffset FromBusinessTime(DateTime localTime) => new(localTime, TimeSpan.FromHours(1));
        public DateTimeOffset FromSaudiTime(DateTime localTime) => new(localTime, TimeSpan.FromHours(3));
        public bool IsValidBusinessTime(DateTime localTime) => true;
    }
}