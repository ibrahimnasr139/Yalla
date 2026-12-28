namespace Infrastructure.Persistence.Configurations
{
    internal sealed class RideFareCounterOfferConfiguration : IEntityTypeConfiguration<RideFareCounterOffer>
    {
        public void Configure(EntityTypeBuilder<RideFareCounterOffer> builder)
        {
            builder.ToTable("RideFareCounterOffers", table =>
            {
                table.HasCheckConstraint(
                    "CK_RideFareCounterOffers_RoundNumber",
                    "\"RoundNumber\" >= 1");

                table.HasCheckConstraint(
                    "CK_RideFareCounterOffers_ProposedFarePiastres",
                    "\"ProposedFarePiastres\" > 0");
            });

            builder.HasOne(x => x.OrderCaptainOffer)
                .WithMany(x => x.RideFareCounterOffers)
                .HasForeignKey(x => x.OrderCaptainOfferId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.PreviousCounterOffer)
                .WithMany()
                .HasForeignKey(x => x.PreviousCounterOfferId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.OrderCaptainOfferId, x.RoundNumber }).IsUnique();

            builder.HasIndex(x => x.PreviousCounterOfferId)
                .IsUnique()
                .HasFilter("\"PreviousCounterOfferId\" IS NOT NULL");
        }
    }
}