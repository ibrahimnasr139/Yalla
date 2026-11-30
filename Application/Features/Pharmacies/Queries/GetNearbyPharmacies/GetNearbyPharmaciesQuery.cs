using Application.Features.Restaurant.Dtos;

namespace Application.Features.Pharmacies.Queries.GetNearbyPharmacies
{
    public sealed record GetNearbyPharmaciesQuery(double Latitude, double Longitude)
        : IRequest<OneOf<IEnumerable<PlaceDto>, Error>>;
}