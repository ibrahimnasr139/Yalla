namespace Infrastructure.Persistence.Configurations
{
    internal sealed class ParcelOrderConfiguration : IEntityTypeConfiguration<ParcelOrder>
    {
        public void Configure(EntityTypeBuilder<ParcelOrder> builder)
        {
            builder.HasKey(x => x.OrderId);

            builder.HasOne(x => x.Order)
                .WithOne(x => x.ParcelOrder)
                .HasForeignKey<ParcelOrder>(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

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
        }
    }
}