namespace Infrastructure.Persistence.Configurations
{
    internal sealed class OrderRatingConfiguration : IEntityTypeConfiguration<OrderRating>
    {
        public void Configure(EntityTypeBuilder<OrderRating> builder)
        {
            builder.HasIndex(or => new { or.OrderId, or.PassengerId, or.CaptainId })
              .IsUnique();

            builder.HasOne(or => or.Order)
                .WithOne(o => o.OrderRating)
                .HasForeignKey<OrderRating>(or => or.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(or => or.Passenger)
                .WithMany(p => p.OrderRatings)
                .HasForeignKey(or => or.PassengerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(or => or.Captain)
                .WithMany(c => c.OrderRatings)
                .HasForeignKey(or => or.CaptainId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}