namespace SMR.Application.DTOs;

/// <summary>Input needed to create a booking. Shared by the CreateBookingCommand and IReservationService so the service can be unit tested independently of MediatR.</summary>
public record CreateBookingRequest(
    string CustomerName,
    string CustomerPhone,
    string VehicleRegistration,
    int GarageId,
    int ServiceTypeId,
    DateTime SlotStart,
    string? Description);
