using Application.Features.Places.Dtos;

namespace Application.Features.Places.Queries.GetPlaceDetails
{
    public sealed record GetPlaceDetailsQuery(string PlaceId, string SessionToken) : IRequest<OneOf<PlaceDetailsDto, Error>>;
}