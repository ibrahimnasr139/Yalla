using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Commands.CreateStoreOrder
{
    public sealed record CreateStoreOrderCommand(ServiceType ServiceType, string StoreId, GooglePlaceLocationDto Pickup,
        string PickupAddressSnapshot, StoreDestinationDto Destination, List<DeliveryItemDto> Items,
        string? CustomerInstructions, List<Guid> AttachmentFileIds, List<PaymentDto> Payments, string IdempotencyKey)
        : IRequest<OneOf<string, Error>>;
}