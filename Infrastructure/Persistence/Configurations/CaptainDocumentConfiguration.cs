namespace Infrastructure.Persistence.Configurations
{
    public sealed class CaptainDocumentConfiguration : IEntityTypeConfiguration<CaptainDocument>
    {
        public void Configure(EntityTypeBuilder<CaptainDocument> builder)
        {
            builder.HasIndex(d => d.CaptainId);

            builder.HasIndex(d => new { d.CaptainId, d.DocumentType })
                .IsUnique()
                .HasFilter("\"SupersededAt\" IS NULL AND \"VerificationStatus\" IN (0, 1)");

            builder.HasOne(d => d.Captain)
                .WithMany(c => c.Documents)
                .HasForeignKey(d => d.CaptainId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(d => d.CaptainVehicle)
                .WithMany(cv => cv.Documents)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(d => d.ReplacesDocument)
                 .WithMany()
                 .HasForeignKey(d => d.ReplacesDocumentId)
                 .OnDelete(DeleteBehavior.Restrict);
        }
    }
}