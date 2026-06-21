using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMR.Domain.Entities;

namespace SMR.Infrastructure.Persistence.Configurations;

public class RepairStatusConfiguration : IEntityTypeConfiguration<RepairStatus>
{
    public void Configure(EntityTypeBuilder<RepairStatus> builder)
    {
        builder.ToTable("RepairStatuses");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.Property(s => s.Name).IsRequired().HasMaxLength(50);

        builder.HasIndex(s => s.Name).IsUnique();
    }
}
