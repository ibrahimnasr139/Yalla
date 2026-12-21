using Domain.Abstractions;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities
{
    public sealed class ApplicationUser : IdentityUser, IAuditable
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? ProfilePicture { get; set; }
        public Gender? Gender { get; set; }
        public bool IsActive { get; set; }
        public bool HasOnboarded { get; set; }
        public DateOnly? BirthDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
        public Passenger? Passenger { get; set; }
        public Captain? Captain { get; set; }
        public ICollection<DevicePushToken> DevicePushTokens { get; set; } = [];
        public ICollection<FileUpload> Files { get; set; } = [];
        public ICollection<Notification> Notifications { get; set; } = [];
        public ICollection<NotificationSetting> NotificationSettings { get; set; } = [];
    }
}