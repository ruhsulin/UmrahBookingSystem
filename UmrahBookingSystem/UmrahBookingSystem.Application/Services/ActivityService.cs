using AutoMapper;
using UmrahBookingSystem.Application.Common.Errors;
using UmrahBookingSystem.Application.Common.Results;
using UmrahBookingSystem.Application.DTOs.Activities;
using UmrahBookingSystem.Application.DTOs.Common;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Application.Interfaces.Services;
using UmrahBookingSystem.Domain.Entities;

namespace UmrahBookingSystem.Application.Services
{
    public class ActivityService : IActivityService
    {
        private readonly IActivityRepository _activityRepository;
        private readonly ICityRepository _cityRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileStorageService;

        private const int MaxImagesPerActivity = 10;
        private const int MaxNameLength = 50;          
        private const int MaxDescriptionLength = 3500; 
        private const string ImageFolder = "activities";

        public ActivityService(IActivityRepository activityRepository, ICityRepository cityRepository,
            IUnitOfWork unitOfWork, IMapper mapper, IFileStorageService fileStorageService)
        {
            _activityRepository = activityRepository;
            _cityRepository = cityRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _fileStorageService = fileStorageService;
        }

        public async Task<Result<IEnumerable<ActivityDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var activities = await _activityRepository.GetAllWithCityAsync(cancellationToken);
            return Result<IEnumerable<ActivityDto>>.Success(_mapper.Map<IEnumerable<ActivityDto>>(activities));
        }

        public async Task<Result<int>> CreateAsync(CreateActivityDto dto, CancellationToken cancellationToken = default)
        {
            var errors = ValidateActivityInput(dto.ActivityName, dto.Description, dto.CityId, dto.StreetName);
            if (dto.Images.Count > MaxImagesPerActivity)
                errors.Add(ActivityErrors.TooManyImages(MaxImagesPerActivity));

            if (errors.Count > 0)
                return Result<int>.Failure(errors.ToArray());

            var city = await _cityRepository.GetByIdAsync(dto.CityId, cancellationToken);
            if (city is null)
                return Result<int>.Failure(Error.NotFound("City"));

            var name = dto.ActivityName.Trim();
            if (await _activityRepository.ExistsByNameInCityAsync(name, dto.CityId, null, cancellationToken))
                return Result<int>.Failure(ActivityErrors.NameAlreadyExistsInCity);

            var filesResult = await SaveImageFilesAsync(dto.Images, cancellationToken);
            if (filesResult.IsFailure)
                return Result<int>.Failure(filesResult.Errors.ToArray());

            var activity = new Activity
            {
                ActivityName = name,
                Description = dto.Description.Trim(),
                Location = new Location
                {
                    CityId = dto.CityId,
                    StreetName = dto.StreetName.Trim(),
                    DoorNumber = dto.DoorNumber?.Trim(),
                    PostalCode = dto.PostalCode?.Trim()
                },
                ActivityImages = filesResult.Value!
                    .Select(url => new ActivityImage { ImageUrl = url })
                    .ToList()
            };

            await _activityRepository.InsertAsync(activity, cancellationToken);
            await SaveChangesOrDeleteFilesAsync(filesResult.Value!, cancellationToken);

            return Result<int>.Success(activity.Id);
        }

        public async Task<Result<int>> AddImagesAsync(int activityId, IReadOnlyList<ImageUploadDto> images,
            CancellationToken cancellationToken = default)
        {
            if (images.Count == 0)
                return Result<int>.Success(0);

            var activity = await _activityRepository.GetByIdWithDetailsAsync(activityId, cancellationToken);
            if (activity is null)
                return Result<int>.Failure(ActivityErrors.NotFound);

            if (activity.ActivityImages.Count + images.Count > MaxImagesPerActivity)
                return Result<int>.Failure(ActivityErrors.TooManyImages(MaxImagesPerActivity));

            var filesResult = await SaveImageFilesAsync(images, cancellationToken);
            if (filesResult.IsFailure)
                return Result<int>.Failure(filesResult.Errors.ToArray());

            foreach (var url in filesResult.Value!)
                activity.ActivityImages.Add(new ActivityImage { ImageUrl = url });

            await SaveChangesOrDeleteFilesAsync(filesResult.Value!, cancellationToken);

            return Result<int>.Success(filesResult.Value!.Count);
        }

        public async Task<Result<UpdateActivityDto>> GetForEditAsync(int id, CancellationToken cancellationToken = default)
        {
            var activity = await _activityRepository.GetByIdWithDetailsAsync(id, cancellationToken);
            if (activity is null)
                return Result<UpdateActivityDto>.Failure(ActivityErrors.NotFound);

            return Result<UpdateActivityDto>.Success(_mapper.Map<UpdateActivityDto>(activity));
        }

        public async Task<Result<int>> UpdateAsync(UpdateActivityDto dto, CancellationToken cancellationToken = default)
        {
            var errors = ValidateActivityInput(dto.ActivityName, dto.Description, dto.CityId, dto.StreetName);
            if (errors.Count > 0)
                return Result<int>.Failure(errors.ToArray());

            var activity = await _activityRepository.GetByIdWithDetailsAsync(dto.Id, cancellationToken);
            if (activity is null)
                return Result<int>.Failure(ActivityErrors.NotFound);

            var city = await _cityRepository.GetByIdAsync(dto.CityId, cancellationToken);
            if (city is null)
                return Result<int>.Failure(Error.NotFound("City"));

            var name = dto.ActivityName.Trim();
            if (await _activityRepository.ExistsByNameInCityAsync(name, dto.CityId, dto.Id, cancellationToken))
                return Result<int>.Failure(ActivityErrors.NameAlreadyExistsInCity);

            activity.ActivityName = name;
            activity.Description = dto.Description.Trim();
            activity.Location.CityId = dto.CityId;
            activity.Location.StreetName = dto.StreetName.Trim();
            activity.Location.DoorNumber = dto.DoorNumber?.Trim();
            activity.Location.PostalCode = dto.PostalCode?.Trim();

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<int>.Success(activity.Id);
        }

        public async Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var activity = await _activityRepository.GetByIdWithDetailsAsync(id, cancellationToken);
            if (activity is null)
                return Result<int>.Failure(ActivityErrors.NotFound);

            if (await _activityRepository.IsUsedInPackageAsync(id, cancellationToken))
                return Result<int>.Failure(ActivityErrors.InUse);

            var imageUrls = activity.ActivityImages.Select(i => i.ImageUrl).ToList();

            _activityRepository.DeleteWithDetails(activity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await DeleteFilesAsync(imageUrls);

            return Result<int>.Success(id);
        }

        public async Task<Result<int>> DeleteImageAsync(int activityId, int imageId,
            CancellationToken cancellationToken = default)
        {
            var activity = await _activityRepository.GetByIdWithDetailsAsync(activityId, cancellationToken);
            if (activity is null)
                return Result<int>.Failure(ActivityErrors.NotFound);

            var image = activity.ActivityImages.FirstOrDefault(i => i.Id == imageId);
            if (image is null)
                return Result<int>.Failure(ActivityErrors.ImageNotFound);

            var imageUrl = image.ImageUrl;

            _activityRepository.RemoveImage(image);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await DeleteFilesAsync(new[] { imageUrl });

            return Result<int>.Success(imageId);
        }

        private async Task<Result<List<string>>> SaveImageFilesAsync(
            IReadOnlyList<ImageUploadDto> images, CancellationToken cancellationToken)
        {
            var savedUrls = new List<string>();
            try
            {
                foreach (var image in images)
                {
                    var saveResult = await _fileStorageService.SaveAsync(
                        image.Content, image.FileName, ImageFolder, cancellationToken);

                    if (saveResult.IsFailure)
                    {
                        await DeleteFilesAsync(savedUrls);
                        return Result<List<string>>.Failure(saveResult.Errors.ToArray());
                    }

                    savedUrls.Add(saveResult.Value!);
                }
            }
            catch
            {
                await DeleteFilesAsync(savedUrls);
                throw;
            }

            return Result<List<string>>.Success(savedUrls);
        }

        private async Task SaveChangesOrDeleteFilesAsync(List<string> newFileUrls, CancellationToken cancellationToken)
        {
            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                await DeleteFilesAsync(newFileUrls);
                throw;
            }
        }

        private async Task DeleteFilesAsync(IEnumerable<string> urls)
        {
            foreach (var url in urls)
                await _fileStorageService.DeleteAsync(url, CancellationToken.None);
        }

        private static List<Error> ValidateActivityInput(string name, string description, int cityId, string streetName)
        {
            var errors = new List<Error>();

            if (string.IsNullOrWhiteSpace(name))
                errors.Add(ActivityErrors.NameRequired);
            else if (name.Trim().Length > MaxNameLength)         
                errors.Add(ActivityErrors.NameTooLong(MaxNameLength));

            if (string.IsNullOrWhiteSpace(description))
                errors.Add(ActivityErrors.DescriptionRequired);
            else if (description.Trim().Length > MaxDescriptionLength)
                errors.Add(ActivityErrors.DescriptionTooLong(MaxDescriptionLength));

            if (cityId <= 0)
                errors.Add(ActivityErrors.CityRequired);

            if (string.IsNullOrWhiteSpace(streetName))
                errors.Add(ActivityErrors.StreetRequired);

            return errors;
        }
    }
}