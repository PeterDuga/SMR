namespace SMR.Domain.Entities;

/// <summary>
/// A single booked appointment. StartDate/EndDate are always computed from
/// the chosen ServiceType.DurationMinutes - never entered free-hand - so a
/// slot's footprint on a mechanic's calendar is always consistent.
/// </summary>
public class Reservation
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int MechanicId { get; set; }

    public int ServiceTypeId { get; set; }

    public int GarageId { get; set; }

    public int StatusId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    /// <summary>Issue description captured from the customer at booking time.</summary>
    public string? Description { get; set; }

    /// <summary>
    /// Human-friendly booking reference shown to the customer on confirmation,
    /// e.g. SMR-20260621-A1B2C3. Independently unique from the primary key so
    /// it can be safely told to a customer over the phone.
    /// </summary>
    public string ReferenceNumber { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public Customer Customer { get; set; } = null!;

    public Mechanic Mechanic { get; set; } = null!;

    public ServiceType ServiceType { get; set; } = null!;

    public Garage Garage { get; set; } = null!;

    public RepairStatus Status { get; set; } = null!;

    /// <summary>
    /// Timestamped, free-text work notes added by the mechanic while the job
    /// is in progress. Modelled as a child collection (rather than a single
    /// "MechanicNotes" string) so the full, ordered history of notes is kept.
    /// </summary>
    public ICollection<ReservationNote> Notes { get; set; } = new List<ReservationNote>();
}
