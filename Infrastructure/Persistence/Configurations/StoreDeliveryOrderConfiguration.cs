namespace Infrastructure.Persistence.Configurations
{
    internal sealed class StoreDeliveryOrderConfiguration : IEntityTypeConfiguration<StoreDeliveryOrder>
    {
        public void Configure(EntityTypeBuilder<StoreDeliveryOrder> builder)
        {
            builder.HasKey(x => x.OrderId);

            builder.HasOne(x => x.Order)
                .WithOne(x => x.StoreDeliveryOrder)
                .HasForeignKey<StoreDeliveryOrder>(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Cart)
                .WithMany(c => c.StoreDeliveryOrders)
                .HasForeignKey(x => x.CartId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.Store)
                .WithMany(r => r.StoreDeliveryOrders)
                .HasForeignKey(x => x.StoreId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}