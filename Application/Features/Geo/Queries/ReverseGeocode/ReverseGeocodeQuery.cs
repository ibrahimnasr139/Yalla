using Application.Features.Geo.Dtos;

namespace Application.Features.Geo.Queries.ReverseGeocode
{
    public sealed record ReverseGeocodeQuery(double Lat, double Lng) : IRequest<OneOf<ReverseGeocodeDto, Error>>;
}