namespace Infrastructure.Persistence.Configurations;

public sealed class MenuConfiguration : IEntityTypeConfiguration<Menu>
{
    public void Configure(EntityTypeBuilder<Menu> builder)
    {
        builder.HasOne(m => m.Store)
            .WithOne(r => r.Menu)
            .HasForeignKey<Menu>(m => m.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.StoreId);
    }
}