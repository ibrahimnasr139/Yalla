using Application.Features.Restaurant.Dtos;

namespace Application.Features.Supermarkets.Queries.GetNearbySupermarkets
{
    public sealed record GetNearbySupermarketsQuery(double Latitude, double Longitude)
        : IRequest<OneOf<IEnumerable<PlaceDto>, Error>>;
}