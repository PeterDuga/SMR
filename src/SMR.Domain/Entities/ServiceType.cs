namespace SMR.Domain.Entities;

/// <summary>
/// A bookable kind of work (Inspection, Service, Repair, Diagnostics, ...).
/// DurationMinutes drives slot-generation and the reservation EndDate
/// calculation, so new service types can be added/edited from the Admin
/// area without any code change.
/// </summary>
public class ServiceType
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int DurationMinutes { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
