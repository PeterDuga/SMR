using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMR.Domain.Entities;

namespace SMR.Infrastructure.Persistence.Configurations;

public class ReservationNoteConfiguration : IEntityTypeConfiguration<ReservationNote>
{
    public void Configure(EntityTypeBuilder<ReservationNote> builder)
    {
        builder.ToTable("ReservationNotes");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Note).IsRequired().HasMaxLength(4000);
        builder.Property(n => n.CreatedAtUtc).IsRequired();

        builder.HasOne(n => n.Reservation)
            .WithMany(r => r.Notes)
            .HasForeignKey(n => n.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(n => n.ReservationId);
    }
}
