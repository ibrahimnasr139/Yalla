namespace Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders", table =>
        {
            table.HasCheckConstraint("CK_Orders_Amounts", "\"Subtotal\" >= 0 AND \"DiscountAmount\" >= 0 " +
                "AND \"DeliveryFee\" >= 0 AND \"TotalAmount\" >= 0");
        });

        builder.Property(x => x.OrderNumber)
            .HasMaxLength(50)
            .HasDefaultValueSql("'ORD_' || nextval('order_numbers_seq')")
            .ValueGeneratedOnAdd()
            .IsRequired();

        builder.Property(x => x.IdempotencyKey)
               .IsRequired()
               .HasMaxLength(100);

        builder.HasOne(o => o.Passenger)
            .WithMany(p => p.Orders)
            .HasForeignKey(x => x.PassengerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CancelledBy)
               .WithMany()
               .HasForeignKey(x => x.CancelledById)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => new { x.PassengerId, x.IdempotencyKey })
               .IsUnique();

        builder.HasIndex(x => x.OrderNumber)
               .IsUnique();
    }
}