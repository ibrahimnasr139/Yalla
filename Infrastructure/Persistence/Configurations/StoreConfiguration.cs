namespace Infrastructure.Persistence.Configurations;

public sealed class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder.ToTable("Stores", table =>
        {
            table.HasCheckConstraint(
                "CK_Stores_Rating",
                "\"Rating\" IS NULL OR (\"Rating\" >= 0 AND \"Rating\" <= 5)");

            table.HasCheckConstraint(
                "CK_Stores_RatingCount",
                "\"RatingCount\" >= 0");

            table.HasCheckConstraint(
                "CK_Stores_Latitude",
                "\"Latitude\" >= -90 AND \"Latitude\" <= 90");

            table.HasCheckConstraint(
                "CK_Stores_Longitude",
                "\"Longitude\" >= -180 AND \"Longitude\" <= 180");
        });

        builder.Property(x => x.GooglePlaceId)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.Rating)
               .HasPrecision(3, 2);

        builder.Property(x => x.Latitude)
               .HasPrecision(10, 7)
               .IsRequired();

        builder.Property(x => x.Longitude)
            .HasPrecision(10, 7)
            .IsRequired();

        builder.HasIndex(x => x.GooglePlaceId)
            .IsUnique();

        builder.HasIndex(x => x.Category);

        builder.HasIndex(x => new { x.IsActive, x.Category });

        builder.HasIndex(x => new { x.Latitude, x.Longitude });
    }
}