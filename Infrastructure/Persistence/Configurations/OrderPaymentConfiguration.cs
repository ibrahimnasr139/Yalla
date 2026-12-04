namespace Infrastructure.Persistence.Configurations
{
    internal sealed class OrderPaymentConfiguration : IEntityTypeConfiguration<OrderPayment>
    {
        public void Configure(EntityTypeBuilder<OrderPayment> builder)
        {
            builder.HasOne(x => x.Order)
                   .WithMany(x => x.Payments)
                   .HasForeignKey(x => x.OrderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.OrderId);

            builder.HasIndex(x => new { x.OrderId, x.Status });
        }
    }
}