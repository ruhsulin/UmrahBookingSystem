using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UmrahBookingSystem.Domain.Entities;

namespace UmrahBookingSystem.Infrastructure.Persistence.Configurations
{
    public class PackageConfiguration : BaseEntityConfiguration<Package>
    {
        public override void Configure(EntityTypeBuilder<Package> builder)
        {
            base.Configure(builder);

            // Last line of defence: free seats can never be below 0 or above the capacity.
            builder.ToTable("Packages", t => t.HasCheckConstraint(
                "CK_Packages_AvailableSpots", "[AvailableSpots] BETWEEN 0 AND [MaxPassenger]"));

            builder.HasKey(p => p.Id);

            builder.Property(p => p.PackageName)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(p => p.DepartureAt)
                .IsRequired();

            builder.Property(p => p.ReturnAt)
                .IsRequired();

            builder.Property(p => p.MaxPassenger)
                .IsRequired();

            builder.Property(p => p.BaggageAllowance)
                .IsRequired();

            builder.Property(p => p.Description)
                .IsRequired()
                .HasMaxLength(2500);

            builder.Property(p => p.CoverImageUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(p => p.DepartureAirport)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.ArrivalAirport)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.TransitAirport)
                .IsRequired(false)
                .HasMaxLength(100);

            builder.Property(p => p.AirlineName)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(p => p.DepartureFlightNumber)
                .IsRequired()
                .HasMaxLength(25);

            builder.Property(p => p.ReturnFlightNumber)
                .IsRequired()
                .HasMaxLength(25);

            builder.Property(p => p.AvailableSpots)
                .IsRequired();

            builder.Property(p => p.Version)
                .IsRequired()
                .IsConcurrencyToken();

            builder.Property(p => p.InfantPrice)
                .IsRequired(false)
                .HasPrecision(18, 2);
        }
    }
}
