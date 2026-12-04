using Microsoft.EntityFrameworkCore;
using UmrahBookingSystem.Application.DTOs.Packages;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Domain.Common;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Infrastructure.Persistence.Context;

namespace UmrahBookingSystem.Infrastructure.Repositories
{
    public class PackageRepository : GenericRepository<Package, int>, IPackageRepository
    {
        public PackageRepository(AppDbContext dbContext) : base(dbContext) { }

        public async Task<List<PackageDto>> GetListAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .OrderBy(p => p.DepartureAt)
                .Select(p => new PackageDto
                {
                    Id = p.Id,
                    PackageName = p.PackageName,
                    DepartureAt = p.DepartureAt,
                    ReturnAt = p.ReturnAt,
                    MaxPassenger = p.MaxPassenger,
                    AvailableSpots = p.AvailableSpots,
                    LowestPrice = p.PackageRooms.Min(r => (decimal?)r.PricePerPerson)
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<Package?> GetForEditAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(p => p.PackageRooms)
                .Include(p => p.PackageHotels)
                .Include(p => p.PackageServices)
                .Include(p => p.PackageActivities)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<bool> HasBookingsAsync(int packageId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<Booking>()
                .AnyAsync(b => b.PackageId == packageId, cancellationToken);
        }

        public async Task<bool> AllExistAsync<TEntity>(IReadOnlyCollection<int> ids,
            CancellationToken cancellationToken = default)
            where TEntity : class, IEntity<int>
        {
            if (ids.Count == 0)
                return true;

            var distinctIds = ids.Distinct().ToList();
            var found = await _dbContext.Set<TEntity>()
                .CountAsync(e => distinctIds.Contains(e.Id), cancellationToken);

            return found == distinctIds.Count;
        }

        public void RemoveLinks<TLink>(IEnumerable<TLink> links) where TLink : BaseEntity
        {
            _dbContext.Set<TLink>().RemoveRange(links.ToList());
        }

        public void DeleteWithDetails(Package package)
        {
            RemoveLinks(package.PackageRooms);
            RemoveLinks(package.PackageHotels);
            RemoveLinks(package.PackageServices);
            RemoveLinks(package.PackageActivities);
            _dbSet.Remove(package);
        }
    }
}