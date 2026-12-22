namespace Infrastructure.Persistence.Configurations
{
    internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.HasOne(n => n.User)
                .WithMany(p => p.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(n => n.Order)
                .WithMany(o => o.Notifications)
                .HasForeignKey(n => n.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(n => n.CaptainDocument)
                .WithMany(cd => cd.Notifications)
                .HasForeignKey(n => n.CaptainDocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}