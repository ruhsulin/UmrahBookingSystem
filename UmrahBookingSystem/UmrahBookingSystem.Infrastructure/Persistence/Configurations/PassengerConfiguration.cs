using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Domain.Enums;

namespace UmrahBookingSystem.Infrastructure.Persistence.Configurations
{
    public class PassengerConfiguration : BaseEntityConfiguration<Passenger>
    {
        public override void Configure(EntityTypeBuilder<Passenger> builder)
        {
            base.Configure(builder);

            builder.ToTable("Passengers", t =>
                t.HasCheckConstraint("CK_Passengers_Gender", "[Gender] IN (N'Male', N'Female')"));
           
            builder.HasKey(p => p.Id);

            builder.Property(p => p.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.LastName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(p => p.DateOfBirth)
                .IsRequired();

            builder.Property(p => p.Gender)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(p => p.PassportNumber)
                .IsRequired(false)
                .HasMaxLength(50);

            builder.Property(p => p.PassportExpiryDate)
                .IsRequired(false);

            builder.Property(p => p.PassportCountryCode)
                .IsRequired(false)
                .HasMaxLength(3);

            builder.Property(p => p.PassportDocumentKey)
                .IsRequired(false)
                .HasMaxLength(500);

            builder.Property(p => p.PhotoDocumentKey)
                .IsRequired(false)
                .HasMaxLength(500);

            builder.Property(p => p.VerificationStatus)
                .HasConversion<string>()
                .HasDefaultValue(VerificationStatus.Pending);

            builder.Property(p => p.VerificationNote)
                .IsRequired(false)
                .HasMaxLength(2500);

            builder.HasOne(p => p.Booking)
                .WithMany(b => b.Passengers)
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.BookingRoom)
                .WithMany(br => br.Passengers)
                .HasForeignKey(p => p.BookingRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Guardian)
                .WithMany(p => p.Dependents)
                .HasForeignKey(p => p.GuardianId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(p => new { p.BookingId, p.PassportNumber })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0 AND [PassportNumber] IS NOT NULL")
                .HasDatabaseName("IX_Passengers_BookingId_PassportNumber");
        }
    }
}
