using Application.Features.Captains.Dtos;

namespace Application.Features.Captains.Queries.GetVerificationStatus
{
    public sealed record GetVerificationStatusQuery : IRequest<OneOf<CaptainVerificationDto, Error>>;
}