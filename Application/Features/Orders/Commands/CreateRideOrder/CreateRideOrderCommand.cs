using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Commands.CreateRideOrder
{
    public sealed record CreateRideOrderCommand(string IdempotencyKey, string OptionId, VehicleType VehicleType,
        PickupDto Pickup, PickupDto Destination, int PassengerOfferedFarePiastres, string? PassengerNote,
        ServiceType ServiceType) : IRequest<OneOf<Guid, Error>>;
}