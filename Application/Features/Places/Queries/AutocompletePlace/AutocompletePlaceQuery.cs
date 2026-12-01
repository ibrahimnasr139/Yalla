using Application.Features.Places.Dtos;

namespace Application.Features.Places.Queries.AutocompletePlace
{
    public sealed record AutocompletePlaceQuery(string Q, double Lat, double Lng) 
        : IRequest<OneOf<PlaceAutocompleteDto, Error>>;
}