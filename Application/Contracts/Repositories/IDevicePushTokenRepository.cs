namespace Application.Contracts.Repositories
{
    public interface IDevicePushTokenRepository
    {
        Task CreateDevicePushTokenAsync(DevicePushToken devicePushToken, CancellationToken cancellationToken);
        Task<DevicePushToken?> GetDevicePushTokenAsync(string token, string userId, CancellationToken cancellationToken);
        Task RemveDevicePushTokenAsync(DevicePushToken devicePushToken, CancellationToken cancellationToken);
    }
}