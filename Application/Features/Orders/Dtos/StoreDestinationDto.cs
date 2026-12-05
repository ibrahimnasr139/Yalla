using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;

namespace Application.Features.Orders.Dtos
{
    public sealed class StoreDestinationDto
    {
        public string Label { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public GooglePlaceLocationDto Location { get; set; } = null!;
    }
}