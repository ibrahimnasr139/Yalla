namespace Application.Contracts.ExternalServices.GooglePlaces.Dtos.Autocomplete
{
    public sealed class PlaceAutocompleteSuggestionDto
    {
        public string PlaceId { get; set; } = default!;
        public string Primary { get; set; } = default!;
        public string? Secondary { get; set; }
        public int? DistanceMeters { get; set; }
    }
}