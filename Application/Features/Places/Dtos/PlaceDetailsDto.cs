using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;

namespace Application.Features.Places.Dtos
{
    public sealed class PlaceDetailsDto
    {
        public string Label { get; set; } = default!;
        public GooglePlaceLocationDto Location { get; set; } = default!;
    }
}