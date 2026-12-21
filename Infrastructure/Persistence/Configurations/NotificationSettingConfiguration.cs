namespace Infrastructure.Persistence.Configurations
{
    internal sealed class NotificationSettingConfiguration : IEntityTypeConfiguration<NotificationSetting>
    {
        public void Configure(EntityTypeBuilder<NotificationSetting> builder)
        {
            builder.HasOne(ns => ns.User)
                .WithMany(u => u.NotificationSettings)
                .HasForeignKey(ns => ns.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}