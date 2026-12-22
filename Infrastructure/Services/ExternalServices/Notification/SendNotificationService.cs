using Application.Contracts.ExternalServices.Notification;
using Application.Contracts.ExternalServices.Notification.Dtos;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Infrastructure.Services.ExternalServices.Notification
{
    public sealed class SendNotificationService : ISendNotificationService
    {
        private readonly NotificationOptions _options;
        private readonly HttpClient _httpClient;

        public SendNotificationService(IOptions<NotificationOptions> options, HttpClient httpClient)
        {
            _options = options.Value;
            _httpClient = httpClient;
        }
        public async Task<PushNotificationResponse> SendNotificationAsync(PushNotificationRequest notificationRequest, CancellationToken cancellationToken)
        {
            var endpoint = _options.PushNotificationEndPoint;
            var json = JsonSerializer.Serialize(notificationRequest);

            var response = await _httpClient.PostAsJsonAsync(endpoint, notificationRequest, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException($"Status: {response.StatusCode} - Body: {errorContent}");
            }

            var result = await response.Content.ReadFromJsonAsync<PushNotificationResponse>(cancellationToken);
            if (result is null)
                throw new Exception("Failed to deserialize response");

            return result;
        }
    }
}