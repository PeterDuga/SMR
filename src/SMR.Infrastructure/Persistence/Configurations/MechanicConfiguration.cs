using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMR.Domain.Entities;

namespace SMR.Infrastructure.Persistence.Configurations;

public class MechanicConfiguration : IEntityTypeConfiguration<Mechanic>
{
    public void Configure(EntityTypeBuilder<Mechanic> builder)
    {
        builder.ToTable("Mechanics");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name).IsRequired().HasMaxLength(150);
        builder.Property(m => m.IsActive).IsRequired().HasDefaultValue(true);

        builder.HasOne(m => m.Garage)
            .WithMany(g => g.Mechanics)
            .HasForeignKey(m => m.GarageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => m.GarageId);
    }
}
