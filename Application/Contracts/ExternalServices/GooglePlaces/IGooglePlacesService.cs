using Application.Contracts.ExternalServices.GooglePlaces.Dtos.Autocomplete;
using Application.Contracts.ExternalServices.GooglePlaces.Dtos.NearbySearch;
using Application.Contracts.ExternalServices.GooglePlaces.Dtos.PlaceDetails;
using Application.Contracts.ExternalServices.GooglePlaces.Dtos.TextSearch;

namespace Application.Contracts.ExternalServices.GooglePlaces
{
    public interface IGooglePlacesService
    {
        Task<NearbySearchResponse> SearchNearbyAsync(NearbySearchRequest request, CancellationToken cancellationToken);
        Task<TextSearchResponse> SearchTextAsync(TextSearchRequest request, CancellationToken cancellationToken);
        Task<PlaceDetailsResponse> GetPlaceDetailsAsync(string placeId, CancellationToken cancellationToken);
        Task<IEnumerable<PlaceAutocompleteSuggestionDto>> AutocompleteAsync(PlaceAutocompleteRequest request, CancellationToken cancellationToken);
    }
}