using Application.Contracts.ExternalServices.GooglePlaces.Dtos.NearbySearch;

namespace Application.Contracts.ExternalServices.GooglePlaces
{
    public interface IGooglePlacesService
    {
        Task<NearbySearchResponse> SearchNearbyAsync(NearbySearchRequest request, CancellationToken cancellationToken);
    }
}