namespace Application.Features.Orders.Commands.RejectOrder
{
    public sealed record RejectOrderCommand(Guid OrderId, RejectOrderReason? Reason) : IRequest<OneOf<string, Error>>;
}