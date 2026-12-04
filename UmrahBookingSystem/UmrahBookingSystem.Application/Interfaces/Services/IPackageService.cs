using UmrahBookingSystem.Application.Common.Results;
using UmrahBookingSystem.Application.DTOs.Packages;

namespace UmrahBookingSystem.Application.Interfaces.Services
{
    public interface IPackageService
    {
        // The admin package list (only the columns the list shows).
        Task<Result<List<PackageDto>>> GetAllAsync(CancellationToken cancellationToken = default);

        // Creates the package with all its bridge rows in one save, or nothing at all.
        Task<Result<int>> CreateAsync(CreatePackageDto dto, CancellationToken cancellationToken = default);
    }
}