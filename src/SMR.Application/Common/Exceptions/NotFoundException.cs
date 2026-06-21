namespace SMR.Application.Common.Exceptions;

/// <summary>Thrown when a requested entity does not exist. Mapped to a friendly message in the UI.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string entityName, object key)
        : base($"\"{entityName}\" with id ({key}) was not found.")
    {
    }

    public NotFoundException(string message) : base(message)
    {
    }
}
