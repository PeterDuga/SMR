using SMR.Application.DTOs;

namespace SMR.Application.Interfaces.Services;

public interface IReservationService
{
    /// <summary>
    /// Builds the list of bookable slots between [fromDate, toDate] (inclusive
    /// dates, slots from 08:00-17:00 each day) for the given service type,
    /// optionally restricted to one garage. A slot is included if at least
    /// one active mechanic at the garage is free for its whole duration.
    /// </summary>
    Task<List<SlotDto>> GetAvailableSlotsAsync(int? garageId, int serviceTypeId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a booking: resolves or creates the customer, assigns the first
    /// free mechanic at the garage for the requested slot, computes the
    /// EndDate from the service type's duration, and persists the reservation.
    /// Throws <see cref="Common.Exceptions.SlotUnavailableException"/> if the
    /// slot is no longer available (race condition).
    /// </summary>
    Task<BookingResultDto> CreateBookingAsync(CreateBookingRequest request, CancellationToken cancellationToken = default);

    Task<List<ReservationDto>> GetByMechanicAsync(int mechanicId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default);

    Task<List<ReservationDto>> GetTodayScheduleAsync(int? garageId, CancellationToken cancellationToken = default);

    /// <summary>General-purpose reservation browser used by the Admin dashboard: any date range, optionally filtered by garage and/or status.</summary>
    Task<List<ReservationDto>> GetReservationsAsync(int? garageId, DateOnly fromDate, DateOnly toDate, int? statusId, CancellationToken cancellationToken = default);

    Task<ReservationDetailDto> GetDetailAsync(int reservationId, CancellationToken cancellationToken = default);

    Task<ReservationNoteDto> AddMechanicNoteAsync(int reservationId, string note, CancellationToken cancellationToken = default);

    Task UpdateStatusAsync(int reservationId, int newStatusId, CancellationToken cancellationToken = default);
}
