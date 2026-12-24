namespace API.Hubs.Common
{
    public sealed class HubResponse<T>
    {
        public bool Success { get; set; }
        public string? Error { get; set; }
        public T? Data { get; set; }
    }
}