namespace Infrastructure.Persistence.Configurations
{
    internal sealed class RideOrderConfiguration : IEntityTypeConfiguration<RideOrder>
    {
        public void Configure(EntityTypeBuilder<RideOrder> builder)
        {
            builder.HasKey(x => x.OrderId);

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

            builder.HasOne(x => x.Order)
               .WithOne(x => x.RideOrder)
               .HasForeignKey<RideOrder>(x => x.OrderId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}