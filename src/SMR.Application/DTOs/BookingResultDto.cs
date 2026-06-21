namespace SMR.Application.DTOs;

public record BookingResultDto(
    int ReservationId,
    string ReferenceNumber,
    string MechanicName,
    string GarageName,
    DateTime StartDate,
    DateTime EndDate);
