using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Queries.GetOrders
{
    public sealed record GetOrdersQuery(Scope Scope, int Limit = 60) : IRequest<OneOf<OrdersDto, Error>>;
}