namespace Application.Features.Notifications.Dtos
{
    public sealed class NotificationSettingsDto
    {
        public bool Orders { get; set; }
        public bool Chat { get; set; }
        public bool Promos { get; set; }
    }
}