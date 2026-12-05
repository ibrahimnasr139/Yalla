namespace Infrastructure.Persistence.Configurations
{
    public sealed class FileUploadConfiguration : IEntityTypeConfiguration<FileUpload>
    {
        public void Configure(EntityTypeBuilder<FileUpload> builder)
        {
            builder.Property(f => f.Size)
                   .HasMaxLength(1100000000)
                   .IsRequired();

            builder.Property(f => f.StorageProvider)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.HasOne(x => x.User)
                 .WithMany(u => u.Files)
                 .HasForeignKey(x => x.UploadedBy)
                 .OnDelete(DeleteBehavior.Restrict);
        }
    }
}