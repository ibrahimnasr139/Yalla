namespace Infrastructure.Persistence.Configurations
{
    internal sealed class DeliveryItemConfiguration : IEntityTypeConfiguration<DeliveryItem>
    {
        public void Configure(EntityTypeBuilder<DeliveryItem> builder)
        {
            builder.HasOne(x => x.StoreDeliveryOrder)
                   .WithMany(x => x.DeliveryItems)
                   .HasForeignKey(x => x.StoreDeliveryOrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.MenuItem)
                   .WithMany(x => x.DeliveryItems)
                   .HasForeignKey(x => x.MenuItemId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}