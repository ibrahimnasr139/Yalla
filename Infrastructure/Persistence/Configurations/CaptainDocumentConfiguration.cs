namespace Infrastructure.Persistence.Configurations
{
    public sealed class CaptainDocumentConfiguration : IEntityTypeConfiguration<CaptainDocument>
    {
        public void Configure(EntityTypeBuilder<CaptainDocument> builder)
        {
            builder.HasIndex(d => d.CaptainId);

            builder.HasIndex(d => d.FileUploadId);

            builder.HasIndex(d => new { d.CaptainId, d.DocumentType }).IsUnique();

            builder.HasOne(d => d.Captain)
                .WithMany(c => c.Documents)
                .HasForeignKey(d => d.CaptainId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(d => d.FileUpload)
                .WithMany(fu => fu.CaptainDocuments)
                .HasForeignKey(d => d.FileUploadId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}