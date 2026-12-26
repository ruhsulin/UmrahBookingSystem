using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Application.Interfaces.Services;
using UmrahBookingSystem.Infrastructure.BackgroundJobs;
using UmrahBookingSystem.Infrastructure.Identity;
using UmrahBookingSystem.Infrastructure.Persistence.Context;
using UmrahBookingSystem.Infrastructure.Persistence.Seed;
using UmrahBookingSystem.Infrastructure.Repositories;
using UmrahBookingSystem.Infrastructure.Services;

namespace UmrahBookingSystem.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddInfrastructureServices(
              this IServiceCollection services,
              IConfiguration configuration)
        {
            services.AddPersistence(configuration);
            services.AddIdentityServices();
            services.AddRepositories();
            services.AddServices();
            services.AddHttpContextAccessor();

            return services;
        }

        private static IServiceCollection AddPersistence(
          this IServiceCollection services,
          IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

                options.UseSeeding((context, _) =>
                {
                    InitialDataSeeder.Seed((AppDbContext)context);
                });

                options.UseAsyncSeeding(async (context, _, cancellationToken) =>
                {
                    InitialDataSeeder.Seed((AppDbContext)context);
                    await Task.CompletedTask;
                });
            });

            return services;  
        }

        private static IServiceCollection AddIdentityServices(this IServiceCollection services)
        {
            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;

                // Password rules: at least 8 characters and one digit, nothing else.
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<AppDbContext>();

            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            return services;
        }

        private static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IHotelRepository, HotelRepository>();
            services.AddScoped<ICityRepository, CityRepository>();
            services.AddScoped<IServiceRepository, ServiceRepository>();
            services.AddScoped<IActivityRepository, ActivityRepository>();
            services.AddScoped<IPackageRepository, PackageRepository>();
            services.AddScoped<IBookingRepository, BookingRepository>();

            return services;
        }

        private static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IFileStorageService, LocalFileStorageService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddSingleton(TimeProvider.System);
            services.AddSingleton<IBusinessClock, BusinessClock>();
            services.AddHostedService<ExpiredHoldReleaser>();

            return services;
        }
    }
}
