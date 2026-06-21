using MediatR;
using SMR.Application.DTOs;

namespace SMR.Application.Features.Bookings;

/// <summary>Books an appointment. See CreateBookingCommandValidator for validation rules and IReservationService.CreateBookingAsync for the booking logic itself.</summary>
public record CreateBookingCommand(
    string CustomerName,
    string CustomerPhone,
    string VehicleRegistration,
    int GarageId,
    int ServiceTypeId,
    DateTime SlotStart,
    string? Description) : IRequest<BookingResultDto>;
