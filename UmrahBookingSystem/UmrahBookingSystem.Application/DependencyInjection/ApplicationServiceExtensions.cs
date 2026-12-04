using Microsoft.Extensions.DependencyInjection;
using UmrahBookingSystem.Application.Interfaces.Services;
using UmrahBookingSystem.Application.Mappings;
using UmrahBookingSystem.Application.Services;

namespace UmrahBookingSystem.Application.DependencyInjection
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IBookingService, BookingService>();
            services.AddAutoMapper(cfg => { }, typeof(BookingProfile));
            services.AddScoped<IHotelService, HotelService>();
            services.AddScoped<ICityService, CityService>();
            services.AddScoped<IServiceService, ServiceService>();
            services.AddScoped<IActivityService, ActivityService>();
            services.AddScoped<IPackageService, PackageService>();
            return services;
        }
    }
}
