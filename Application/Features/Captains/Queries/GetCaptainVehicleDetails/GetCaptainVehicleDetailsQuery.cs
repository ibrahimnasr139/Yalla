using Application.Features.Captains.Dtos;

namespace Application.Features.Captains.Queries.GetCaptainVehicleDetails
{
    public sealed record GetCaptainVehicleDetailsQuery : IRequest<OneOf<CaptainVehicleDetailsDto, Error>>;
}