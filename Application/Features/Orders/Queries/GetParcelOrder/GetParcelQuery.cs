using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Queries.GetParcelOrder
{
    public sealed record GetParcelQuery(ServiceType ServiceType, double PickupLat, double PickupLng, double DestLat,
        double DestLng, PackageSize PackageSize, int PackageCount) : IRequest<OneOf<ParcelDto, Error>>;
}