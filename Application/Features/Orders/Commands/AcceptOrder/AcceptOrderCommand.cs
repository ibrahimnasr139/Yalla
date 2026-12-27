using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Commands.AcceptOrder
{
    public sealed record AcceptOrderCommand(Guid OrderId) : IRequest<OneOf<AcceptOrderDto, Error>>;
}