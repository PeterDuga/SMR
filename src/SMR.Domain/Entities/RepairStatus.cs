namespace SMR.Domain.Entities;

/// <summary>
/// Lookup table backing SMR.Domain.Enums.ReservationStatus.
/// Kept as a real table (rather than a hard-coded enum only) so the
/// workflow can change in the future without a schema migration.
/// </summary>
public class RepairStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
