namespace Infrastructure.Persistence.Configurations
{
    public sealed class CaptainLocationConfiguration : IEntityTypeConfiguration<CaptainLocation>
    {
        public void Configure(EntityTypeBuilder<CaptainLocation> builder)
        {
            builder.ToTable("CaptainLocations", table =>
            {
                table.HasCheckConstraint(
                    "CK_CaptainLocations_Latitude",
                    "\"Latitude\" >= -90 AND \"Latitude\" <= 90");

                table.HasCheckConstraint(
                    "CK_CaptainLocations_Longitude",
                    "\"Longitude\" >= -180 AND \"Longitude\" <= 180");

                table.HasCheckConstraint(
                    "CK_CaptainLocations_Accuracy",
                    "\"Accuracy\" IS NULL OR \"Accuracy\" >= 0");

                table.HasCheckConstraint(
                    "CK_CaptainLocations_Heading",
                    "\"Heading\" IS NULL OR (\"Heading\" >= 0 AND \"Heading\" < 360)");
            });

            builder.HasKey(l => l.CaptainId);

            builder.Property(l => l.H3Index)
                .HasMaxLength(20)
                .IsRequired();

            builder.HasIndex(l => l.H3Index);

            builder.HasOne(l => l.Captain)
                .WithOne(c => c.Location)
                .HasForeignKey<CaptainLocation>(l => l.CaptainId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}