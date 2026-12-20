using Microsoft.AspNetCore.Identity;
using UmrahBookingSystem.Domain.Constants;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Infrastructure.Persistence.Context;

namespace UmrahBookingSystem.Infrastructure.Persistence.Seed
{
    public static class InitialDataSeeder
    {
        private static User SeedBootstrapAdmin(AppDbContext context)
        {
            // Check if system user already exists
            var existing = context.DomainUsers.FirstOrDefault(u => u.Id == "system");
            if (existing != null)
                return existing;

            var systemUser = new User
            {
                Id = "system",
                FirstName = "System",
                LastName = "Bootstrap",
                Email = "system@umrah.local",
                PhoneNumber = "0000000000",
                DateOfBirth = new DateTime(1991, 1, 1),
                LocationId = null, 
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            context.DomainUsers.Add(systemUser);
            context.SaveChanges();

            return systemUser;
        }

        private static void SeedCountries(AppDbContext context, User createdBy)
        {
            var countryNames = new[] { "Kosovo", "Albania", "Macedonia", "Saudi Arabia" };

            foreach (var name in countryNames)
            {
                if (!context.Countries.Any(c => c.CountryName == name)) 
                {
                    context.Countries.Add(new Country
                    {
                        CountryName = name,
                        CreatedBy = createdBy.Id,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            context.SaveChanges();
        }

        private static City SeedCities(AppDbContext context, User createdBy)
        {
            var citiesByCountry = new Dictionary<string, string[]>
            {
                ["Kosovo"] = new[] { "Pristina", "Prizren" },
                ["Albania"] = new[] { "Tirana", "Durrës" },
                ["Macedonia"] = new[] { "Skopje", "Tetovo" },
                ["Saudi Arabia"] = new[] { "Makkah", "Medina" }
            };

            foreach (var (countryName, cityNames) in citiesByCountry)
            {
                var country = context.Countries.First(c => c.CountryName == countryName);

                foreach (var name in cityNames)
                {
                    if (!context.Cities.Any(c => c.CityName == name && c.CountryId == country.Id))
                    {
                        context.Cities.Add(new City
                        {
                            CityName = name,
                            CountryId = country.Id,
                            CreatedBy = createdBy.Id,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }
            }

            context.SaveChanges();
            return context.Cities.First(c => c.CityName == "Pristina" && c.Country.CountryName == "Kosovo");
        }

        private static Location SeedLocations(AppDbContext context, User createdBy, City city)
        {
            var existing = context.Locations.FirstOrDefault(l =>
                l.CityId == city.Id && l.StreetName == "HQ");

            if (existing != null)
                return existing;

            var location = new Location
            {
                CityId = city.Id,
                StreetName = "HQ",
                DoorNumber = null,
                PostalCode = null,
                CreatedBy = createdBy.Id,
                CreatedAt = DateTime.UtcNow
            };

            context.Locations.Add(location);
            context.SaveChanges();

            return location;
        }

        private static void PromoteBootstrapAdmin(AppDbContext context, User admin, Location location)
        {
            if (admin.LocationId != null)
                return;

            admin.LocationId = location.Id;

            context.SaveChanges();
        }

        private static void SeedRoles(AppDbContext context)
        {
            foreach (var name in new[] { Roles.Admin, Roles.Client })
            {
                if (!context.Roles.Any(r => r.NormalizedName == name.ToUpperInvariant()))
                {
                    context.Roles.Add(new IdentityRole
                    {
                        Name = name,
                        NormalizedName = name.ToUpperInvariant()
                    });
                }
            }

            context.SaveChanges();
        }

        public static void Seed(AppDbContext context)
        {
            var bootstrapAdmin = SeedBootstrapAdmin(context);
            SeedRoles(context);
            SeedCountries(context, bootstrapAdmin);
            var city = SeedCities(context, bootstrapAdmin);
            var location = SeedLocations(context, bootstrapAdmin, city);
            PromoteBootstrapAdmin(context, bootstrapAdmin, location);  // ← last, after everything else exists
        }
    }
}
