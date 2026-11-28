namespace Infrastructure.Persistence.Configurations;

public sealed class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.HasOne(c => c.Passenger)
            .WithOne(p => p.Cart)
            .HasForeignKey<Cart>(c => c.PassengerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Restaurant)
            .WithMany(r => r.Carts)
            .HasForeignKey(c => c.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.RestaurantId);
        builder.HasIndex(x => x.PassengerId).IsUnique();
    }
}