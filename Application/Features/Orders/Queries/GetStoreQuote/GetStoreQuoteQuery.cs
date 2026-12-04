using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Queries.GetStoreQuote
{
    public sealed record GetStoreQuoteQuery(string? StoreId, double? PickupLat, double? PickupLng, double DestLat, 
        double DestLng) : IRequest<OneOf<StoreQuoteDto, Error>>;
}