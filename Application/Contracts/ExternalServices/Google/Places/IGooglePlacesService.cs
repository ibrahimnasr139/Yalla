using Application.Contracts.ExternalServices.Google.Places.Dtos.NearbySearch;
using Application.Contracts.ExternalServices.Google.Places.Dtos.PlaceDetails;
using Application.Contracts.ExternalServices.Google.Places.Dtos.TextSearch;

namespace Application.Contracts.ExternalServices.Google.Places
{
    public interface IGooglePlacesService
    {
        Task<NearbySearchResponse> SearchNearbyAsync(NearbySearchRequest request, CancellationToken cancellationToken);
        Task<TextSearchResponse> SearchTextAsync(TextSearchRequest request, CancellationToken cancellationToken);
        Task<PlaceDetailsResponse> GetPlaceDetailsAsync(string placeId, string? sessionToken, CancellationToken cancellationToken);
    }
}