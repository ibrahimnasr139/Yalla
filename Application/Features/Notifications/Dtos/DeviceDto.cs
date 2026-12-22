namespace Application.Features.Notifications.Dtos
{
    public sealed class DeviceDto
    {
        public string DeviceId { get; set; } = default!;
        public string DeviceName { get; set; } = default!;
        public Platform Platform { get; set; }
        public string DeviceModel { get; set; } = default!;
    }
}