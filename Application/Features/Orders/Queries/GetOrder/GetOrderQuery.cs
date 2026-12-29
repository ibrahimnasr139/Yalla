using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Queries.GetOrder
{
    public sealed record GetOrderQuery(Guid OrderId) : IRequest<OneOf<OrderDto, Error>>;
}