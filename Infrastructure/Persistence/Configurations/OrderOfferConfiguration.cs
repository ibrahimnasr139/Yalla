namespace Infrastructure.Persistence.Configurations;

public sealed class OrderOfferConfiguration : IEntityTypeConfiguration<OrderOffer>
{
    public void Configure(EntityTypeBuilder<OrderOffer> builder)
    {
        builder.Property(x => x.DiscountAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        //builder.HasOne(oi => oi.Order)
        //    .WithMany(o => o.OrderOffers)
        //    .HasForeignKey(x => x.OrderId)
        //    .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(oi => oi.Offer)
            .WithMany(o => o.OrderOffers)
            .HasForeignKey(x => x.OfferId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => x.OrderId);

        builder.HasIndex(x => x.OfferId);
    }
}