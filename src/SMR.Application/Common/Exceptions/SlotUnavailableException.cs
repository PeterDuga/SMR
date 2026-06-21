namespace SMR.Application.Common.Exceptions;

/// <summary>
/// Thrown when the slot requested for a booking is no longer free - either
/// because application-level validation found an overlap, or because the
/// database's unique constraint rejected a concurrent insert for the same
/// mechanic/start-time. The UI catches this and asks the customer to pick
/// another slot.
/// </summary>
public class SlotUnavailableException : Exception
{
    public SlotUnavailableException()
        : base("That slot has just been booked by someone else. Please choose another slot.")
    {
    }

    public SlotUnavailableException(string message) : base(message)
    {
    }
}
