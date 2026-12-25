using UmrahBookingSystem.Application.DTOs.Packages;
using UmrahBookingSystem.Domain.Common;
using UmrahBookingSystem.Domain.Entities;

namespace UmrahBookingSystem.Application.Interfaces.Repositories
{
    public interface IPackageRepository : IGenericRepository<Package, int>
    {
        // Admin list, with the admin's filters (null / All / false = not filtered).
        Task<List<PackageDto>> GetAdminListAsync(DateTimeOffset now, string? name, DateTimeOffset? departureFrom,
                                                 DateTimeOffset? departureTo, PackageStatusFilter status, bool nightsMismatchOnly,
                                                 CancellationToken cancellationToken = default);

        // Public list: upcoming, priced, nights match, plus the visitor's filters (null = not filtered)
        Task<List<ClientPackageCardDto>> GetClientListAsync( DateTimeOffset now, DateTimeOffset? departureFrom, DateTimeOffset? departureTo,
                                                             decimal? minPrice, decimal? maxPrice, CancellationToken cancellationToken = default);

        // Tracked, with all four bridge tables, for edit and delete.
        Task<Package?> GetForEditAsync(int id, CancellationToken cancellationToken = default);

        // Select projection for the details page; split query: one SQL query per collection.
        Task<PackageDetailsDto?> GetDetailsAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> HasBookingsAsync(int packageId, CancellationToken cancellationToken = default);

        // Free seats move by the same difference as the capacity.
        // False when seats that are already sold would disappear.
        Task<bool> ChangeCapacityAsync(int packageId, int newCapacity, CancellationToken cancellationToken = default);

        // True when every id belongs to an existing, not soft-deleted row.
        Task<bool> AllExistAsync<TEntity>(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default)
            where TEntity : class, IEntity<int>;

        // Bridge rows; SaveChanges turns the delete into a soft delete.
        void RemoveLinks<TLink>(IEnumerable<TLink> links) where TLink : BaseEntity;

        // Soft-deletes the bridge rows first, then the package.
        void DeleteWithDetails(Package package);
    }
}