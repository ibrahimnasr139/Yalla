namespace Infrastructure.Persistence.Configurations
{
    public sealed class CaptainDocumentFileConfiguration : IEntityTypeConfiguration<CaptainDocumentFile>
    {
        public void Configure(EntityTypeBuilder<CaptainDocumentFile> builder)
        {
            builder.HasIndex(file => file.CaptainDocumentId);

            builder.HasIndex(file => file.FileUploadId);

            builder.HasIndex(file => new { file.CaptainDocumentId, file.Side }).IsUnique();

            builder.HasOne(file => file.CaptainDocument)
                .WithMany(document => document.Files)
                .HasForeignKey(file => file.CaptainDocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(file => file.FileUpload)
                .WithMany(upload => upload.CaptainDocumentFiles)
                .HasForeignKey(file => file.FileUploadId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
