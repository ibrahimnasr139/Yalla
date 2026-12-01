namespace Application.Features.Places.Dtos
{
    public sealed record PlaceAutocompleteDto(IEnumerable<PlaceAutocompleteItemDto> Items);
    public sealed record PlaceAutocompleteItemDto(string PlaceId, string Primary, string? Secondary);
}