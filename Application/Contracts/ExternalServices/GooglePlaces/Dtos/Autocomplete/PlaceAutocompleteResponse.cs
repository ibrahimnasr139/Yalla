namespace Application.Contracts.ExternalServices.GooglePlaces.Dtos.Autocomplete
{
    public sealed class PlaceAutocompleteResponse
    {
        public List<GoogleSuggestionDto> Suggestions { get; set; } = [];
    }
    public sealed class GoogleSuggestionDto
    {
        public GooglePlacePredictionDto? PlacePrediction { get; set; }
    }
    public sealed class GooglePlacePredictionDto
    {
        public string? PlaceId { get; set; }
        public GoogleStructuredFormatDto? StructuredFormat { get; set; }
        public int? DistanceMeters { get; set; }
    }
    public sealed class GoogleStructuredFormatDto
    {
        public GoogleTextDto? MainText { get; set; }

        public GoogleTextDto? SecondaryText { get; set; }
    }
    public sealed class GoogleTextDto
    {
        public string? Text { get; set; }
    }
}