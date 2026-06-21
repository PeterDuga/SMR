namespace SMR.Domain.Entities;

/// <summary>
/// A single timestamped mechanic work-note entry against a reservation.
/// </summary>
public class ReservationNote
{
    public int Id { get; set; }

    public int ReservationId { get; set; }

    public string Note { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public Reservation Reservation { get; set; } = null!;
}
