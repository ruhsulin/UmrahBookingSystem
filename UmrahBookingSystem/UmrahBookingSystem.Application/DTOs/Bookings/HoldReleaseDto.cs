namespace UmrahBookingSystem.Application.DTOs.Bookings
{
    // One run of the job how many holds were released, and which ones failed.
    public sealed record HoldReleaseDto(int Released, IReadOnlyList<HoldReleaseFailure> Failures);

    public sealed record HoldReleaseFailure(int BookingId, Exception Error);
}