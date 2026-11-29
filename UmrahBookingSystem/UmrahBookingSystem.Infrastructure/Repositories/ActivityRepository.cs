using Microsoft.EntityFrameworkCore;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Infrastructure.Persistence.Context;

namespace UmrahBookingSystem.Infrastructure.Repositories
{
    public class ActivityRepository : GenericRepository<Activity, int>, IActivityRepository
    {
        public ActivityRepository(AppDbContext dbContext) : base(dbContext) { }

        public async Task<IEnumerable<Activity>> GetAllWithCityAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                         .Include(a => a.Location)
                         .ThenInclude(l => l.City)
                         .Include(a => a.ActivityImages.OrderBy(i => i.Id).Take(1))
                         .AsNoTracking()
                         .ToListAsync(cancellationToken);
        }

        public async Task<Activity?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                         .Include(a => a.Location)
                         .Include(a => a.ActivityImages)
                         .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<bool> IsUsedInPackageAsync(int activityId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<PackageActivity>()
                         .AnyAsync(pa => pa.ActivityId == activityId, cancellationToken);
        }

        public async Task<bool> ExistsByNameInCityAsync(string name, int cityId, int? excludeId = null,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(a =>
                    a.ActivityName == name
                    && a.Location.CityId == cityId
                    && (excludeId == null || a.Id != excludeId),
                cancellationToken);
        }

        public void DeleteWithDetails(Activity activity)
        {
            _dbContext.Set<ActivityImage>().RemoveRange(activity.ActivityImages.ToList());
            _dbSet.Remove(activity);
            _dbContext.Set<Location>().Remove(activity.Location);
        }

        public void RemoveImage(ActivityImage image)
        {
            _dbContext.Set<ActivityImage>().Remove(image);
        }
    }
}