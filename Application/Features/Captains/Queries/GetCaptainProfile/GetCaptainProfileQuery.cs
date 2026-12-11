using Application.Features.Captains.Dtos;

namespace Application.Features.Captains.Queries.GetCaptainProfile
{
    public sealed record GetCaptainProfileQuery : IRequest<OneOf<CaptainProfileDto, Error>>;
}