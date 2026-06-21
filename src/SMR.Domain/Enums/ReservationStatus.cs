namespace SMR.Domain.Enums;

/// <summary>
/// Mirrors the rows seeded into the RepairStatuses table.
/// Kept as an enum so application/handler code can reference statuses
/// without round-tripping to the database, while the RepairStatus table
/// remains the source of truth for display names (and can be extended
/// with new statuses without a code change).
/// </summary>
public enum ReservationStatus
{
    Scheduled = 1,
    InProgress = 2,
    Completed = 3,
    NoShow = 4
}
