namespace Infrastructure.Persistence.Configurations;

public sealed class OfferItemConfiguration : IEntityTypeConfiguration<OfferItem>
{
    public void Configure(EntityTypeBuilder<OfferItem> builder)
    {
        builder.ToTable("OfferItems", table =>
        {
            table.HasCheckConstraint(
                "CK_OfferItems_Quantity",
                "\"Quantity\" > 0");

            table.HasCheckConstraint(
                "CK_OfferItems_RewardDiscountValue",
                "\"RewardDiscountValue\" IS NULL OR \"RewardDiscountValue\" > 0");
        });

        builder.Property(x => x.RewardDiscountValue)
            .HasPrecision(18, 2);

        builder.HasOne(oi => oi.Offer)
            .WithMany(o => o.OfferItems)
            .HasForeignKey(x => x.OfferId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(oi => oi.MenuItem)
            .WithMany(mi => mi.OfferItems)
            .HasForeignKey(x => x.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.OfferId);

        builder.HasIndex(x => x.MenuItemId);

        builder.HasIndex(x => new { x.OfferId, x.MenuItemId, x.Role }).IsUnique();
    }
}