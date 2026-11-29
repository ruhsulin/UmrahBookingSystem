using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Domain.Entities;

public interface IActivityRepository : IGenericRepository<Activity, int>
{
    Task<IEnumerable<Activity>> GetAllWithCityAsync(CancellationToken cancellationToken = default);

    Task<Activity?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> IsUsedInPackageAsync(int activityId, CancellationToken cancellationToken = default);


    Task<bool> ExistsByNameInCityAsync(string name, int cityId, int? excludeId = null,
        CancellationToken cancellationToken = default);


    void DeleteWithDetails(Activity activity);

    void RemoveImage(ActivityImage image);
}