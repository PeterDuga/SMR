using Microsoft.EntityFrameworkCore;
using SMR.Domain.Entities;

namespace SMR.Infrastructure.Persistence;

public class SmrDbContext : DbContext
{
    public SmrDbContext(DbContextOptions<SmrDbContext> options) : base(options)
    {
    }

    public DbSet<Garage> Garages => Set<Garage>();

    public DbSet<Mechanic> Mechanics => Set<Mechanic>();

    public DbSet<ServiceType> ServiceTypes => Set<ServiceType>();

    public DbSet<RepairStatus> RepairStatuses => Set<RepairStatus>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Reservation> Reservations => Set<Reservation>();

    public DbSet<ReservationNote> ReservationNotes => Set<ReservationNote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SmrDbContext).Assembly);
    }
}
