using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Queries.GetRideQuote
{
    public sealed record GetQuoteQuery(ServiceType ServiceType, double PickupLatitude, double PickupLongitude,
        double DestinationLatitude, double DestinationLongitude, VehicleType VehicleType) : IRequest<OneOf<OrderQuoteDto, Error>>;
}