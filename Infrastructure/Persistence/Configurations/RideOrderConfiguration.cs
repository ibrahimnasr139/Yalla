namespace Infrastructure.Persistence.Configurations
{
    internal sealed class RideOrderConfiguration : IEntityTypeConfiguration<RideOrder>
    {
        public void Configure(EntityTypeBuilder<RideOrder> builder)
        {
            builder.HasKey(x => x.OrderId);

            builder.HasOne(x => x.Order)
               .WithOne(x => x.RideOrder)
               .HasForeignKey<RideOrder>(x => x.OrderId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}