using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UmrahBookingSystem.Domain.Entities;

namespace UmrahBookingSystem.Infrastructure.Persistence.Configurations
{
    public class PackageHotelConfiguration : BaseEntityConfiguration<PackageHotel>
    {
        public override void Configure(EntityTypeBuilder<PackageHotel> builder)
        {
            base.Configure(builder);

            builder.ToTable("PackageHotels", t =>
            {
                t.HasCheckConstraint("CK_PackageHotels_Nights", "[Nights] > 0");
                t.HasCheckConstraint("CK_PackageHotels_StayOrder", "[StayOrder] > 0");
            });

            builder.HasKey(ph => ph.Id);

            builder.Property(ph => ph.PackageId)
                .IsRequired();

            builder.Property(ph => ph.HotelId)
                .IsRequired();

            builder.Property(ph => ph.Nights)
                .IsRequired();

            builder.Property(ph => ph.StayOrder)
                .IsRequired();

            builder.HasIndex(ph => new { ph.PackageId, ph.StayOrder })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0")
                .HasDatabaseName("IX_PackageHotels_PackageId_StayOrder");

            builder.HasIndex(ph => new { ph.PackageId, ph.HotelId })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0")
                .HasDatabaseName("IX_PackageHotels_PackageId_HotelId");

            builder.HasOne(ph => ph.Hotel)
                .WithMany(h => h.PackageHotels)
                .HasForeignKey(ph => ph.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ph => ph.Package)
                .WithMany(p => p.PackageHotels)
                .HasForeignKey(ph => ph.PackageId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
