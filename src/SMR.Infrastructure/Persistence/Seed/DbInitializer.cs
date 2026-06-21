using Microsoft.EntityFrameworkCore;
using SMR.Domain.Common;
using SMR.Domain.Entities;
using SMR.Domain.Enums;

namespace SMR.Infrastructure.Persistence.Seed;

/// <summary>
/// Applies pending EF Core migrations (creating the database on first run)
/// and seeds enough reference + sample data for the app to be usable
/// immediately, with no manual setup step. Safe to call on every startup -
/// every seed step is idempotent (checked with an Any() guard).
/// </summary>
public static class DbInitializer
{
    public static async Task InitialiseAsync(SmrDbContext context)
    {
        await context.Database.MigrateAsync();

        await SeedRepairStatusesAsync(context);
        await SeedServiceTypesAsync(context);
        var garages = await SeedGaragesAsync(context);
        var mechanics = await SeedMechanicsAsync(context, garages);
        await SeedSampleReservationsAsync(context, garages, mechanics);
    }

    private static async Task SeedRepairStatusesAsync(SmrDbContext context)
    {
        if (await context.RepairStatuses.AnyAsync())
        {
            return;
        }

        context.RepairStatuses.AddRange(
            new RepairStatus { Id = (int)ReservationStatus.Scheduled, Name = "Scheduled" },
            new RepairStatus { Id = (int)ReservationStatus.InProgress, Name = "In Progress" },
            new RepairStatus { Id = (int)ReservationStatus.Completed, Name = "Completed" },
            new RepairStatus { Id = (int)ReservationStatus.NoShow, Name = "No-Show" });

        await context.SaveChangesAsync();
    }

    private static async Task SeedServiceTypesAsync(SmrDbContext context)
    {
        if (await context.ServiceTypes.AnyAsync())
        {
            return;
        }

        context.ServiceTypes.AddRange(
            new ServiceType { Name = "Inspection", DurationMinutes = 30, IsActive = true },
            new ServiceType { Name = "Service", DurationMinutes = 60, IsActive = true },
            new ServiceType { Name = "Repair", DurationMinutes = 120, IsActive = true },
            new ServiceType { Name = "Diagnostics", DurationMinutes = 45, IsActive = true });

        await context.SaveChangesAsync();
    }

    private static async Task<List<Garage>> SeedGaragesAsync(SmrDbContext context)
    {
        if (!await context.Garages.AnyAsync())
        {
            context.Garages.AddRange(
                new Garage { Name = "Downtown Garage", Street = "12 Main Street", Town = "Springfield" },
                new Garage { Name = "Northside Garage", Street = "45 Industrial Road", Town = "Springfield" },
                new Garage { Name = "Riverside Garage", Street = "8 Quay Lane", Town = "Riverton" });

            await context.SaveChangesAsync();
        }

        return await context.Garages.OrderBy(g => g.Id).ToListAsync();
    }

    private static async Task<List<Mechanic>> SeedMechanicsAsync(SmrDbContext context, List<Garage> garages)
    {
        if (!await context.Mechanics.AnyAsync())
        {
            var downtown = garages.First(g => g.Name == "Downtown Garage");
            var northside = garages.First(g => g.Name == "Northside Garage");
            var riverside = garages.First(g => g.Name == "Riverside Garage");

            context.Mechanics.AddRange(
                new Mechanic { GarageId = downtown.Id, Name = "John Doe", IsActive = true },
                new Mechanic { GarageId = downtown.Id, Name = "Maria Garcia", IsActive = true },
                new Mechanic { GarageId = northside.Id, Name = "Tom Becker", IsActive = true },
                new Mechanic { GarageId = northside.Id, Name = "Aisha Khan", IsActive = true },
                new Mechanic { GarageId = riverside.Id, Name = "Liam O'Connor", IsActive = true });

            await context.SaveChangesAsync();
        }

        return await context.Mechanics.OrderBy(m => m.Id).ToListAsync();
    }

    private static async Task SeedSampleReservationsAsync(SmrDbContext context, List<Garage> garages, List<Mechanic> mechanics)
    {
        if (await context.Reservations.AnyAsync())
        {
            return;
        }

        var serviceTypes = await context.ServiceTypes.ToListAsync();
        var inspection = serviceTypes.First(s => s.Name == "Inspection");
        var service = serviceTypes.First(s => s.Name == "Service");
        var repair = serviceTypes.First(s => s.Name == "Repair");
        var diagnostics = serviceTypes.First(s => s.Name == "Diagnostics");

        var downtown = garages.First(g => g.Name == "Downtown Garage");
        var northside = garages.First(g => g.Name == "Northside Garage");

        var john = mechanics.First(m => m.Name == "John Doe");
        var maria = mechanics.First(m => m.Name == "Maria Garcia");
        var tom = mechanics.First(m => m.Name == "Tom Becker");

        var customers = new[]
        {
            new Customer { Name = "Alice Brown", Phone = "555-0101", VehicleRegistration = "ABC123" },
            new Customer { Name = "Bob Wilson", Phone = "555-0102", VehicleRegistration = "DEF456" },
            new Customer { Name = "Carla Diaz", Phone = "555-0103", VehicleRegistration = "GHI789" },
            new Customer { Name = "David Lee", Phone = "555-0104", VehicleRegistration = "JKL012" }
        };
        context.Customers.AddRange(customers);
        await context.SaveChangesAsync();

        var today = DateTime.Today;

        var reservations = new[]
        {
            BuildReservation(customers[0], john, downtown, inspection, today.AddHours(9), ReservationStatus.InProgress, "Customer reports a rattling noise from the front left wheel."),
            BuildReservation(customers[1], maria, downtown, service, today.AddHours(10), ReservationStatus.Scheduled, "Routine 20,000 mile service."),
            BuildReservation(customers[2], tom, northside, diagnostics, today.AddHours(11), ReservationStatus.Scheduled, "Check-engine light has been on for two days."),
            BuildReservation(customers[3], john, downtown, repair, today.AddDays(1).AddHours(9), ReservationStatus.Scheduled, "Replace worn brake pads, front axle."),
        };

        context.Reservations.AddRange(reservations);
        await context.SaveChangesAsync();

        // Give the in-progress job a couple of timestamped work notes, to
        // demonstrate the mechanic's note history on first run.
        var inProgress = reservations.First(r => r.StatusId == (int)ReservationStatus.InProgress);
        context.ReservationNotes.AddRange(
            new ReservationNote { ReservationId = inProgress.Id, Note = "Inspected front suspension, found a loose heat shield.", CreatedAtUtc = DateTime.UtcNow.AddMinutes(-20) },
            new ReservationNote { ReservationId = inProgress.Id, Note = "Heat shield re-secured, re-testing for noise.", CreatedAtUtc = DateTime.UtcNow.AddMinutes(-5) });

        await context.SaveChangesAsync();
    }

    private static Reservation BuildReservation(
        Customer customer, Mechanic mechanic, Garage garage, ServiceType serviceType,
        DateTime start, ReservationStatus status, string description) =>
        new()
        {
            CustomerId = customer.Id,
            MechanicId = mechanic.Id,
            GarageId = garage.Id,
            ServiceTypeId = serviceType.Id,
            StatusId = (int)status,
            StartDate = start,
            EndDate = start.AddMinutes(serviceType.DurationMinutes),
            Description = description,
            ReferenceNumber = ReservationReferenceGenerator.Generate(start),
            CreatedAtUtc = DateTime.UtcNow
        };
}
