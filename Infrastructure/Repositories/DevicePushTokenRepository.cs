namespace Infrastructure.Repositories
{
    internal class DevicePushTokenRepository : IDevicePushTokenRepository
    {
        private readonly AppDbContext _context;

        public DevicePushTokenRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateDevicePushTokenAsync(DevicePushToken devicePushToken, CancellationToken cancellationToken)
        {
            await _context.DevicePushTokens.AddAsync(devicePushToken, cancellationToken);
        }
        public async Task<DevicePushToken?> GetDevicePushTokenAsync(string token, string userId, CancellationToken cancellationToken)
        {
            return await _context.DevicePushTokens.AsNoTracking().FirstOrDefaultAsync(dt => dt.Token == token && dt.UserId == userId, cancellationToken);
        }
        public async Task RemveDevicePushTokenAsync(DevicePushToken devicePushToken, CancellationToken cancellationToken)
        {
            _context.DevicePushTokens.Remove(devicePushToken);
            await Task.CompletedTask;
        }
    }
}