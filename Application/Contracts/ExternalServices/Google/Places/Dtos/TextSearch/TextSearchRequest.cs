namespace Application.Contracts.ExternalServices.Google.Places.Dtos.TextSearch
{
    public sealed class TextSearchRequest
    {
        public required string TextQuery { get; init; }

        public int PageSize { get; init; } = 20;

        public string? PageToken { get; init; }

        public double? Latitude { get; init; }

        public double? Longitude { get; init; }

        public double? Radius { get; init; }
    }
}