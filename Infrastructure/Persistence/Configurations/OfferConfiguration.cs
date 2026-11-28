namespace Infrastructure.Persistence.Configurations;

public sealed class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> builder)
    {
        builder.ToTable("Offers", table =>
        {
            table.HasCheckConstraint(
                "CK_Offers_DateRange",
                "\"EndAt\" IS NULL OR \"EndAt\" > \"StartAt\"");

            table.HasCheckConstraint(
                "CK_Offers_DiscountValue",
                "\"DiscountValue\" IS NULL OR \"DiscountValue\" > 0");
        });

        builder.Property(x => x.DiscountValue)
            .HasPrecision(18, 2);

        builder.HasOne(o => o.Restaurant)
            .WithMany(r => r.Offers)
            .HasForeignKey(x => x.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.RestaurantId);
    }
}