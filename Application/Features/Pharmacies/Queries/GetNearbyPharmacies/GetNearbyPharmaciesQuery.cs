using Application.Features.Pharmacies.Dtos;

namespace Application.Features.Pharmacies.Queries.GetNearbyPharmacies
{
    public sealed record GetNearbyPharmaciesQuery(double Latitude, double Longitude)
        : IRequest<OneOf<IEnumerable<NearbyPharmacyDto>, Error>>;
}