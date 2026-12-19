namespace UmrahBookingSystem.Application.DTOs.Packages
{
    // Admin list status. "Departed" = the plane has left (business clock), the same moment the client list uses to hide a package.
    public enum PackageStatusFilter
    {
        All = 0,
        Upcoming = 1,
        Departed = 2
    }
}