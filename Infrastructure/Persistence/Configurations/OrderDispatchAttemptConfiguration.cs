namespace Infrastructure.Persistence.Configurations
{
    internal sealed class OrderDispatchAttemptConfiguration : IEntityTypeConfiguration<OrderDispatchAttempt>
    {
        public void Configure(EntityTypeBuilder<OrderDispatchAttempt> builder)
        {
            builder.HasOne(x => x.Order)
                .WithMany(o => o.OrderDispatchAttempts)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Offers)
                .WithOne(o => o.OrderDispatchAttempt)
                .HasForeignKey(x => x.OrderDispatchAttemptId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}