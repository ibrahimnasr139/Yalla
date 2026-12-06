using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Commands.CreateStoreOrder
{
    public sealed record CreateStoreOrderCommand(string IdempotencyKey, ServiceType ServiceType, string? StoreId,
        GooglePlaceType StoreCategory, PickupDto Pickup, PickupDto Destination, List<DeliveryItemDto>? Items,
        string? CustomerInstructions, List<Guid>? AttachmentFileIds, List<PaymentDto> Payments, int? ExpectedTotalPiastres)
        : IRequest<OneOf<string, Error>>;
}