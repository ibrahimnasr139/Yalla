namespace Application.Contracts.ExternalServices.GooglePlaces.Dtos.Autocomplete
{
    public sealed record PlaceAutocompleteRequest(string Input, string? SessionToken, double? Latitude, double? Longitude);
}