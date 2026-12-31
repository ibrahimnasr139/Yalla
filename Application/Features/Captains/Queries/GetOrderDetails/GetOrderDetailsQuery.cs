using Application.Features.Captains.Dtos;

namespace Application.Features.Captains.Queries.GetOrderDetails
{
    public sealed record GetOrderDetailsQuery(Guid OrderId) : IRequest<OneOf<CaptainOrderDetailsDto, Error>>;
}