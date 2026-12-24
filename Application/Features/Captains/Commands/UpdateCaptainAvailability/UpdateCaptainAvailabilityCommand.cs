using Application.Features.Captains.Dtos;

namespace Application.Features.Captains.Commands.UpdateCaptainAvailability
{
    public sealed record UpdateCaptainAvailabilityCommand(bool Online) : IRequest<OneOf<CaptainAvailabilityDto, Error>>;
}