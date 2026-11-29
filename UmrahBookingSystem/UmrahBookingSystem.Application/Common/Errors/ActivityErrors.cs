using UmrahBookingSystem.Application.Common.Results;

public static class ActivityErrors
{
    public static readonly Error NotFound = Error.NotFound("Activity");
    public static readonly Error ImageNotFound = Error.NotFound("ActivityImage");

    public static readonly Error NameRequired =
        new("Activity.NameRequired", "Activity name is required.");
    public static readonly Error DescriptionRequired =
        new("Activity.DescriptionRequired", "Description is required.");
    public static readonly Error CityRequired =
        new("Activity.CityRequired", "City is required.");
    public static readonly Error StreetRequired =
        new("Activity.StreetRequired", "Street name is required.");
    public static readonly Error NameAlreadyExistsInCity =
        new("Activity.NameAlreadyExistsInCity", "An activity with this name already exists in this city.");
    public static readonly Error InUse =
        new("Activity.InUse", "This activity is used in a package and cannot be deleted.");

    public static Error NameTooLong(int max) =>
        new("Activity.NameTooLong", $"Activity name can be at most {max} characters.");
    public static Error DescriptionTooLong(int max) =>
        new("Activity.DescriptionTooLong", $"Description can be at most {max} characters.");
    public static Error TooManyImages(int max) =>
        new("Activity.TooManyImages", $"An activity can have at most {max} images.");
}