using Application.Features.Restaurant.Dtos;

namespace Application.Features.Restaurant.Queries.GetRestaurantCartQuote
{
    public sealed record GetRestaurantCartQuoteQuery(Guid RestaurantId, double DestLat, double DestLng)
        : IRequest<OneOf<RestaurantCartQuoteDto, Error>>;
}