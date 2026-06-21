namespace SMR.Application.DTOs;

/// <summary>Full reservation detail, including the customer's notes and the mechanic's timestamped work-note history.</summary>
public record ReservationDetailDto(
    int Id,
    string ReferenceNumber,
    DateTime StartDate,
    DateTime EndDate,
    int StatusId,
    string StatusName,
    string? Description,
    int MechanicId,
    string MechanicName,
    int GarageId,
    string GarageName,
    int ServiceTypeId,
    string ServiceTypeName,
    int DurationMinutes,
    CustomerDto Customer,
    IReadOnlyList<ReservationNoteDto> Notes);
