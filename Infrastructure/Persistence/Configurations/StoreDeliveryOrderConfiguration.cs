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

            builder.Property(x => x.PickupLatitude)
                .HasPrecision(10, 7)
                .IsRequired();

            builder.Property(x => x.PickupLongitude)
                .HasPrecision(10, 7)
                .IsRequired();

            builder.Property(x => x.DestinationLatitude)
                .HasPrecision(10, 7)
                .IsRequired();

            builder.Property(x => x.DestinationLongitude)
                .HasPrecision(10, 7)
                .IsRequired();

            builder.HasOne(x => x.Cart)
                .WithMany(c => c.StoreDeliveryOrders)
                .HasForeignKey(x => x.CartId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Store)
                .WithMany(r => r.StoreDeliveryOrders)
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}