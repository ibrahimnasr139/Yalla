namespace Infrastructure.Persistence.Configurations
{
    internal sealed class CartItemOptionConfiguration : IEntityTypeConfiguration<CartItemOption>
    {
        public void Configure(EntityTypeBuilder<CartItemOption> builder)
        {
            builder.HasOne(x => x.CartItem)
                   .WithMany(x => x.CartItemOptions)
                   .HasForeignKey(x => x.CartItemId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.MenuOption)
               .WithMany(x => x.CartItemOptions)
               .HasForeignKey(x => x.MenuOptionId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.CartItemId, x.MenuOptionId })
               .IsUnique();
        }
    }
}