using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.Garages;

public record GetGaragesQuery : IRequest<List<GarageDto>>;

public class GetGaragesQueryHandler : IRequestHandler<GetGaragesQuery, List<GarageDto>>
{
    private readonly IGarageService _garageService;

    public GetGaragesQueryHandler(IGarageService garageService)
    {
        _garageService = garageService;
    }

    public Task<List<GarageDto>> Handle(GetGaragesQuery request, CancellationToken cancellationToken) =>
        _garageService.GetAllAsync(cancellationToken);
}
