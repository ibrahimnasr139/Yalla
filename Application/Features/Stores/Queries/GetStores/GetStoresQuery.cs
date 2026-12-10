using Application.Features.Restaurant.Dtos;

namespace Application.Features.Stores.Queries.GetStores
{
    public sealed record GetStoresQuery(GooglePlaceType? Category, double Lat, double Lng, string Sort = "distance",
        bool? Open = null, bool? FreeDelivery = null, string? Q = null, string? Cursor = null, int? Limit = 20)
        : IRequest<OneOf<PlacesDto, Error>>;

    public sealed record PlacesDto(IEnumerable<PlaceDto> Items, string? NextCursor);
}