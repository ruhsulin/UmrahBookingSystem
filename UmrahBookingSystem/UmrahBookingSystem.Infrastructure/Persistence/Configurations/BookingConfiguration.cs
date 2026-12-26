using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Infrastructure.Persistence.Configurations
{
    public class BookingConfiguration : BaseEntityConfiguration<Booking>
    {
        public override void Configure(EntityTypeBuilder<Booking> builder)
        {
            base.Configure(builder);

            builder.ToTable("Bookings", t =>
                    t.HasCheckConstraint("CK_Bookings_SeatCount", "[SeatCount] > 0"));

            builder.HasKey(b => b.Id);

            builder.Property(b => b.SeatCount)
                .IsRequired();

            builder.Property(b => b.TotalPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(b => b.Reference)
                .IsRequired()
                .HasMaxLength(9);                    // "TP-" + 6 characters

            builder.Property(b => b.InfantPrice)
                .IsRequired(false)
                .HasPrecision(18, 2);

            builder.Property(b => b.IdempotencyKey)
                .IsRequired();

            builder.Property(b => b.HoldExpiresAt)
                .IsRequired(false);

            builder.Property(b => b.Status)
                .HasConversion<string>()
                .HasMaxLength(20)                    // longest value: "PaymentOverdue"
                .IsRequired()
                .HasDefaultValue(BookingStatus.Pending);

            builder.Property(b => b.TermsAcceptedAt)
                .IsRequired();

            builder.HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Package)
                .WithMany(p => p.Bookings)
                .HasForeignKey(b => b.PackageId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(b => b.UserId)
                .HasDatabaseName("IX_Bookings_UserId");

            builder.HasIndex(b => b.PackageId)
               .HasDatabaseName("IX_Bookings_PackageId");

            builder.HasIndex(b => b.Reference)
               .IsUnique()
               .HasDatabaseName("IX_Bookings_Reference");

            // Unique per client: one client's key can't block another client's booking.
            builder.HasIndex(b => new { b.UserId, b.IdempotencyKey })
               .IsUnique()
               .HasDatabaseName("IX_Bookings_UserId_IdempotencyKey");

            // One active hold per client.
            builder.HasIndex(b => b.UserId, "IX_Bookings_UserId_ActiveHold")
               .IsUnique()
               .HasFilter("[Status] = N'Pending' AND [IsDeleted] = 0");
        }
    }
}
