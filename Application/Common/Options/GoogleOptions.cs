namespace Application.Common.Options
{
    public sealed class GoogleOptions
    {
        public string ApiKey { get; set; } = string.Empty;
        public string PlacesBaseUrl { get; set; } = string.Empty;
        public string RoutesBaseUrl { get; set; } = string.Empty;
        public string GeocodingBaseUrl { get; set; } = string.Empty;
    }
}