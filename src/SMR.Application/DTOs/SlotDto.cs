namespace SMR.Application.DTOs;

/// <summary>
/// One offerable slot for a given service type. A slot is "available" as
/// soon as at least one mechanic at the garage is free for its whole span -
/// the customer never picks a mechanic directly (the first free mechanic is
/// assigned automatically when the booking is made).
/// </summary>
public record SlotDto(
    int GarageId,
    string GarageName,
    int ServiceTypeId,
    DateTime StartDate,
    DateTime EndDate);
