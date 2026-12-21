using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class NotificationSetting : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public bool Orders { get; set; } = true;
        public bool Chat { get; set; } = true;
        public bool Promos { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;
    }
}