using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;

namespace Application.Contracts.ExternalServices.Google.Places.Dtos.PlaceDetails
{
    public sealed class PlaceDetailsResponse
    {
        public string? Id { get; set; }
        public GooglePlaceLocalizedTextDto? DisplayName { get; set; }
        public string? FormattedAddress { get; set; }
        public GooglePlaceLocationDto? Location { get; set; }
        public GooglePlaceLocalizedTextDto? PrimaryTypeDisplayName { get; set; }
        public double? Rating { get; set; }
        public int? UserRatingCount { get; set; }
        public string? NationalPhoneNumber { get; set; }
        public string? InternationalPhoneNumber { get; set; }
        public GooglePlaceOpeningHoursDto? CurrentOpeningHours { get; set; }
        public List<GooglePlacePhotoDto>? Photos { get; set; }
    }
}