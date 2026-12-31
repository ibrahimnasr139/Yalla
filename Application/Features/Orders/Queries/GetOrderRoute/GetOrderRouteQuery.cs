using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Queries.GetOrderRoute
{
    public sealed record GetOrderRouteQuery(Guid OrderId, double OriginLat, double OriginLng, Target Target) 
        : IRequest<OneOf<OrderRouteDto, Error>>;
}