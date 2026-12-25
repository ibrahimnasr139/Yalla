namespace Infrastructure.Persistence.Configurations
{
    internal sealed class OrderCaptainOfferConfiguration : IEntityTypeConfiguration<OrderCaptainOffer>
    {
        public void Configure(EntityTypeBuilder<OrderCaptainOffer> builder)
        {
            builder.HasOne(oco => oco.Captain)
                .WithMany(c => c.OrderCaptainOffers)
                .HasForeignKey(oco => oco.CaptainId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(oco => oco.Order)
                .WithMany(o => o.OrderCaptainOffers)
                .HasForeignKey(oco => oco.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}