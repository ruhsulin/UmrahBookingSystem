using UmrahBookingSystem.Application.Common.Results;
using UmrahBookingSystem.Application.DTOs.Packages;

namespace UmrahBookingSystem.Application.Interfaces.Services
{
    public interface IPackageService
    {
        // The admin package list (only the columns the list shows).
        Task<Result<List<PackageDto>>> GetAdminListAsync(AdminPackageFilterDto filter, CancellationToken cancellationToken = default);
        // The public package list: what a visitor may see right now.
        Task<Result<List<ClientPackageCardDto>>> GetClientListAsync(ClientPackageFilterDto filter, CancellationToken cancellationToken = default);
        // Everything the details page shows; hotel check-in and check-out dates are calculated, not stored.
        Task<Result<PackageDetailsDto>> GetDetailsAsync(int id, CancellationToken cancellationToken = default);

        // The public details page: same visibility rules as the client list, but a departed package still opens.
        Task<Result<PackageDetailsDto>> GetClientDetailsAsync(int id, CancellationToken cancellationToken = default);

        // Creates the package with all its bridge rows in one save, or nothing at all.
        Task<Result<int>> CreateAsync(CreatePackageDto dto, CancellationToken cancellationToken = default);

        Task<Result<UpdatePackageDto>> GetForEditAsync(int id, CancellationToken cancellationToken = default);

        // Updates fields and reconciles every bridge table; all or nothing.
        Task<Result<int>> UpdateAsync(UpdatePackageDto dto, CancellationToken cancellationToken = default);

        // Soft-deletes the package and its bridge rows; blocked when bookings exist.
        Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}