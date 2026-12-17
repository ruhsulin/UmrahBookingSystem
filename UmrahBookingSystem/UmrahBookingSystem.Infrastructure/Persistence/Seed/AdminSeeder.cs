using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Globalization;
using UmrahBookingSystem.Domain.Constants;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Infrastructure.Identity;
using UmrahBookingSystem.Infrastructure.Persistence.Context;

namespace UmrahBookingSystem.Infrastructure.Persistence.Seed
{
    public static class AdminSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var logger = services.GetRequiredService<ILoggerFactory>()
                                 .CreateLogger(typeof(AdminSeeder));

            var section = services.GetRequiredService<IConfiguration>().GetSection("Seed:Admin");

            var email = section["Email"];
            var password = section["Password"];

            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                // Config is missing: fine only if an admin already exists.
                var admins = await userManager.GetUsersInRoleAsync(Roles.Admin);

                if (admins.Count > 0)
                {
                    logger.LogWarning(
                        "Admin seed skipped: Seed:Admin config is missing, but an admin already exists.");
                    return;
                }

                logger.LogError(
                    "Startup stopped: no admin exists and Seed:Admin:Email or Seed:Admin:Password is missing in configuration.");
                throw new InvalidOperationException(
                    "No admin exists and the Seed:Admin configuration is missing.");
            }

            var context = services.GetRequiredService<AppDbContext>();

            // Idempotent: the admin already exists, nothing to do.
            if (await userManager.FindByEmailAsync(email) is not null)
                return;

            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var id = Guid.NewGuid().ToString();

                context.DomainUsers.Add(new User
                {
                    Id = id,
                    FirstName = section["FirstName"] ?? "System",
                    LastName = section["LastName"] ?? "Admin",
                    Email = email,
                    PhoneNumber = section["PhoneNumber"] ?? "0000000000",
                    DateOfBirth = DateTime.Parse(
                        section["DateOfBirth"] ?? "2000-01-01", CultureInfo.InvariantCulture),
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                });
                await context.SaveChangesAsync();

                var account = new ApplicationUser
                {
                    Id = id,
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var created = await userManager.CreateAsync(account, password);
                if (!created.Succeeded)
                    throw new InvalidOperationException(
                        "Admin seed failed: " + string.Join("; ", created.Errors.Select(e => e.Description)));

                var inRole = await userManager.AddToRoleAsync(account, Roles.Admin);
                if (!inRole.Succeeded)
                    throw new InvalidOperationException(
                        "Admin seed failed: " + string.Join("; ", inRole.Errors.Select(e => e.Description)));

                await transaction.CommitAsync();
            }
            // In case two app instances seed at the same time
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();

                if (await userManager.FindByEmailAsync(email) is not null)
                {
                    logger.LogWarning(ex,
                        "Admin seed skipped: the admin was created by another instance at the same time.");
                    return;
                }

                logger.LogError(ex,
                    "Admin seed failed: no admin account exists. The application will not start.");
                throw;
            }
        }
    }
}
