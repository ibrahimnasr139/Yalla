namespace Infrastructure.Persistence.Configurations;

public sealed class MenuConfiguration : IEntityTypeConfiguration<Menu>
{
    public void Configure(EntityTypeBuilder<Menu> builder)
    {
        builder.HasOne(m => m.Restaurant)
            .WithOne(r => r.Menu)
            .HasForeignKey<Menu>(m => m.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.RestaurantId);
    }
}