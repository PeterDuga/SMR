using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMR.Domain.Entities;

namespace SMR.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Phone).IsRequired().HasMaxLength(30);
        builder.Property(c => c.VehicleRegistration).IsRequired().HasMaxLength(20);

        // Backs the "find existing customer by Name + Phone + VehicleRegistration"
        // lookup used by the booking flow, and prevents duplicate customer rows
        // for the exact same person/vehicle/phone combination.
        builder.HasIndex(c => new { c.Name, c.Phone, c.VehicleRegistration })
            .IsUnique()
            .HasDatabaseName("IX_Customers_Name_Phone_VehicleRegistration");
    }
}
