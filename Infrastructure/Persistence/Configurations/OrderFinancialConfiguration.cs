namespace Infrastructure.Persistence.Configurations
{
    internal sealed class OrderFinancialConfiguration : IEntityTypeConfiguration<OrderFinancial>
    {
        public void Configure(EntityTypeBuilder<OrderFinancial> builder)
        {
            builder.HasOne(of => of.Captain)
                .WithMany(c => c.OrderFinancials)
                .HasForeignKey(of => of.CaptainId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(of => of.Order)
                .WithOne(o => o.OrderFinancial)
                .HasForeignKey<OrderFinancial>(of => of.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}