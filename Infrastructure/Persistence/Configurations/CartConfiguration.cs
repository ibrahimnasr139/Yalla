namespace Infrastructure.Persistence.Configurations;

public sealed class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.HasOne(c => c.Passenger)
            .WithMany(p => p.Carts)
            .HasForeignKey(c => c.PassengerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Store)
            .WithMany(r => r.Carts)
            .HasForeignKey(c => c.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.StoreId);
        builder.HasIndex(x => new { x.PassengerId, x.StoreId }).IsUnique();
    }
}