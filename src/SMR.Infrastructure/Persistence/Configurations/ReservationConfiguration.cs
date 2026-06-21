using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMR.Domain.Entities;

namespace SMR.Infrastructure.Persistence.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservations");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Description).HasMaxLength(2000);
        builder.Property(r => r.ReferenceNumber).IsRequired().HasMaxLength(30);
        builder.Property(r => r.CreatedAtUtc).IsRequired();
        builder.Property(r => r.StartDate).IsRequired();
        builder.Property(r => r.EndDate).IsRequired();

        builder.HasOne(r => r.Customer)
            .WithMany(c => c.Reservations)
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Mechanic)
            .WithMany(m => m.Reservations)
            .HasForeignKey(r => r.MechanicId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.ServiceType)
            .WithMany(s => s.Reservations)
            .HasForeignKey(r => r.ServiceTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Garage)
            .WithMany(g => g.Reservations)
            .HasForeignKey(r => r.GarageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Status)
            .WithMany(s => s.Reservations)
            .HasForeignKey(r => r.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        // --- Double-booking prevention (database layer) ---
        // No mechanic can have two reservations starting at the exact same
        // moment. Combined with the application-level overlap check (see
        // ReservationService / CreateBookingCommandValidator), this closes
        // the race window where two concurrent requests both pick the same
        // mechanic + slot start before either has committed.
        builder.HasIndex(r => new { r.MechanicId, r.StartDate })
            .IsUnique()
            .HasDatabaseName("IX_Reservations_MechanicId_StartDate_Unique");

        builder.HasIndex(r => r.ReferenceNumber)
            .IsUnique()
            .HasDatabaseName("IX_Reservations_ReferenceNumber_Unique");

        builder.HasIndex(r => new { r.GarageId, r.StartDate })
            .HasDatabaseName("IX_Reservations_GarageId_StartDate");
    }
}
