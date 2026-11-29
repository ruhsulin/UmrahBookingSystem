using UmrahBookingSystem.Application.Common.Results;
using UmrahBookingSystem.Application.DTOs.Activities;
using UmrahBookingSystem.Application.DTOs.Common;

public interface IActivityService
{
    Task<Result<IEnumerable<ActivityDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<int>> CreateAsync(CreateActivityDto dto, CancellationToken cancellationToken = default);
    Task<Result<UpdateActivityDto>> GetForEditAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<int>> UpdateAsync(UpdateActivityDto dto, CancellationToken cancellationToken = default);
    Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<int>> AddImagesAsync(int activityId, IReadOnlyList<ImageUploadDto> images, CancellationToken cancellationToken = default);
    Task<Result<int>> DeleteImageAsync(int activityId, int imageId, CancellationToken cancellationToken = default);
}