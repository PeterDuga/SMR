namespace SMR.Web.State;

/// <summary>
/// Per-circuit state for the "act as" mechanic picker used by the Mechanic
/// Dashboard. Authentication/login is explicitly out of scope for this MVP
/// (see README "Out of scope"); this is the documented stand-in.
/// </summary>
public class AppState
{
    public int? ActingMechanicId { get; private set; }

    public string? ActingMechanicName { get; private set; }

    public event Action? OnChange;

    public void SetActingMechanic(int? mechanicId, string? mechanicName)
    {
        ActingMechanicId = mechanicId;
        ActingMechanicName = mechanicName;
        OnChange?.Invoke();
    }
}
