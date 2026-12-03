namespace Infrastructure.Persistence.Configurations;

public sealed class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.Property(x => x.GooglePlaceId)
            .HasMaxLength(255)
            .IsRequired();

        builder.HasIndex(x => x.GooglePlaceId)
            .IsUnique();
    }
}