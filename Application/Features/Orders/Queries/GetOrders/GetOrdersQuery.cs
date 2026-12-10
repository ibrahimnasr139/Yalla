using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Queries.GetOrders
{
    public sealed record GetOrdersQuery(Scope Scope, int? Limit) : IRequest<OneOf<OrdersDto, Error>>;
}