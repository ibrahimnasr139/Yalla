using Application.Features.Captains.Dtos;

namespace Application.Features.Captains.Queries.GetCaptainTodayStats
{
    public sealed record GetCaptainTodayStatsQuery : IRequest<OneOf<CaptainTodayStatsDto, Error>>;
}