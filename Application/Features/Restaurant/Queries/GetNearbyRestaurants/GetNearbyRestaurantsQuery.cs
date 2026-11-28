using Application.Features.Restaurant.Dtos;

namespace Application.Features.Restaurant.Queries.GetNearbyRestaurants
{
    public sealed record GetNearbyRestaurantsQuery(double Longitude, double Latitude)
        : IRequest<OneOf<IEnumerable<NearbyRestaurantDto>, Error>>;
}