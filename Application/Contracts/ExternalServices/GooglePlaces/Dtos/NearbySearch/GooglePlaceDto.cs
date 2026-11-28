namespace Application.Contracts.ExternalServices.GooglePlaces.Dtos.NearbySearch
{
    public sealed class GooglePlaceDto
    {
        public string Id { get; set; } = string.Empty;

        public GooglePlaceLocalizedTextDto? DisplayName { get; set; }

        public string? FormattedAddress { get; set; }

        public GooglePlaceLocationDto? Location { get; set; }

        public string? PrimaryType { get; set; }

        public GooglePlaceLocalizedTextDto? PrimaryTypeDisplayName { get; set; }

        public List<string> Types { get; set; } = [];

        public double? Rating { get; set; }

        public int? UserRatingCount { get; set; }

        public List<GooglePlacePhotoDto> Photos { get; set; } = [];

        public GooglePlaceOpeningHoursDto? CurrentOpeningHours { get; set; }
    }
}