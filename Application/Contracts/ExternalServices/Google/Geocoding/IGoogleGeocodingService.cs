using static Application.Contracts.ExternalServices.Google.Geocoding.Dtos.ReverseGeocode;

namespace Application.Contracts.ExternalServices.Google.Geocoding
{
    public interface IGoogleGeocodingService
    {
        Task<ReverseGeocodeResponse> ReverseGeocodeAsync(double latitude, double longitude, CancellationToken cancellationToken);
    }
}