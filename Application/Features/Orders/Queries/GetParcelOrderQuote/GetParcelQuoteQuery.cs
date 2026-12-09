using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Queries.GetParcelOrderQuote
{
    public sealed record GetParcelQuoteQuery(ServiceType ServiceType, double PickupLat, double PickupLng, double DestLat,
        double DestLng, PackageSize PackageSize, int PackageCount) : IRequest<OneOf<QuoteDto, Error>>;
}