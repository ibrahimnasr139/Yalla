using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Commands.CreateParcelOrder
{
    public sealed record CreatParcelOrderCommand(ServiceType ServiceType, PickupDto Pickup, PickupDto Destination,
        SenderDto Sender, SenderDto Receiver, PackageDto Package, PaidBy PaidBy, List<PaymentDto> Payments,
        string? DeliveryNotes, string IdempotencyKey) : IRequest<OneOf<string, Error>>;
}