namespace Infrastructure.Persistence.Configurations
{
    internal sealed class OrderAssignmentConfiguration : IEntityTypeConfiguration<OrderAssignment>
    {
        public void Configure(EntityTypeBuilder<OrderAssignment> builder)
        {
            builder.HasOne(oa => oa.Order)
                .WithMany(o => o.OrderAssignments)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(oa => oa.Captain)
                .WithMany(c => c.OrderAssignments)
                .HasForeignKey(x => x.CaptainId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(oa => oa.AcceptedOffer)
                .WithOne(oc => oc.OrderAssignment)
                .HasForeignKey<OrderAssignment>(x => x.AcceptedOfferId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.OrderId);
            builder.HasIndex(x => x.CaptainId);

            builder.HasIndex(x => x.CaptainId)
                .IsUnique()
                .HasFilter("\"Status\" IN (0, 1, 2)");

            builder.HasIndex(x => x.OrderId)
                .IsUnique()
                .HasFilter("\"Status\" IN (0, 1, 2)");
        }
    }
}