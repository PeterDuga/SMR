namespace SMR.Domain.Common;

/// <summary>
/// Generates the human-friendly booking reference shown to customers on
/// confirmation, e.g. "SMR-20260621-A1B2C3". Centralised here (rather than
/// duplicated between the booking service and the seed data) since the
/// format is a Domain-level concept.
/// </summary>
public static class ReservationReferenceGenerator
{
    public static string Generate(DateTime date) =>
        $"SMR-{date:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
}
