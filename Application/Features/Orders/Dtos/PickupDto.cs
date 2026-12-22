using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;

namespace Application.Features.Orders.Dtos
{
    public sealed class PickupDto
    {
        public string Label { get; set; } = default!;
        public GooglePlaceLocationDto Location { get; set; } = default!;
    }
}