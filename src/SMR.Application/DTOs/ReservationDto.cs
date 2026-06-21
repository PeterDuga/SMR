namespace SMR.Application.DTOs;

/// <summary>Lightweight reservation projection used for dashboards and lists.</summary>
public record ReservationDto(
    int Id,
    string ReferenceNumber,
    DateTime StartDate,
    DateTime EndDate,
    int StatusId,
    string StatusName,
    int MechanicId,
    string MechanicName,
    int GarageId,
    string GarageName,
    int ServiceTypeId,
    string ServiceTypeName,
    int CustomerId,
    string CustomerName,
    string CustomerPhone,
    string VehicleRegistration);
