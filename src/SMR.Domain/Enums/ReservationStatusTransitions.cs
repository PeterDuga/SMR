namespace SMR.Domain.Enums;

/// <summary>
/// Encodes the allowed reservation status workflow:
/// Scheduled -> In Progress -> Completed, with No-Show reachable from
/// Scheduled or In Progress. Terminal statuses (Completed, No-Show) cannot
/// be changed further. Setting the same status again is treated as a no-op
/// and allowed, to tolerate double-clicks from the UI.
/// </summary>
public static class ReservationStatusTransitions
{
    private static readonly Dictionary<ReservationStatus, ReservationStatus[]> AllowedNextStatuses = new()
    {
        [ReservationStatus.Scheduled] = new[] { ReservationStatus.InProgress, ReservationStatus.NoShow },
        [ReservationStatus.InProgress] = new[] { ReservationStatus.Completed, ReservationStatus.NoShow },
        [ReservationStatus.Completed] = Array.Empty<ReservationStatus>(),
        [ReservationStatus.NoShow] = Array.Empty<ReservationStatus>()
    };

    public static bool CanTransition(ReservationStatus from, ReservationStatus to)
    {
        if (from == to)
        {
            return true;
        }

        return AllowedNextStatuses.TryGetValue(from, out var allowed) && allowed.Contains(to);
    }
}
