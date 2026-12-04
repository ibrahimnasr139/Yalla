namespace Infrastructure.Persistence.Configurations;

public sealed class OrderOfferItemConfiguration : IEntityTypeConfiguration<OrderOfferItem>
{
    public void Configure(EntityTypeBuilder<OrderOfferItem> builder)
    {
        builder.Property(x => x.DiscountAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(ofi => ofi.OrderOffer)
            .WithMany(of => of.OrderOfferItems)
            .HasForeignKey(x => x.OrderOfferId)
            .OnDelete(DeleteBehavior.Cascade);

        //builder.HasOne(ofi => ofi.OrderItem)
        //    .WithMany(oi => oi.OrderOfferItems)
        //    .HasForeignKey(x => x.OrderItemId)
        //    .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.OrderOfferId);

        //builder.HasIndex(x => x.OrderItemId);
    }
}