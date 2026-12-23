namespace Infrastructure.Persistence.Configurations
{
    public sealed class CaptainVehiclePhotoConfiguration : IEntityTypeConfiguration<CaptainVehiclePhoto>
    {
        public void Configure(EntityTypeBuilder<CaptainVehiclePhoto> builder)
        {
            builder.HasIndex(p => p.VehicleId);

            builder.HasIndex(p => p.FileUploadId);

            builder.HasIndex(p => new { p.VehicleId, p.PhotoType })
                .IsUnique()
                .HasFilter("\"SupersededAt\" IS NULL AND \"VerificationStatus\" IN (0, 1)");

            builder.HasOne(p => p.CaptainVehicle)
                .WithMany(v => v.Photos)
                .HasForeignKey(p => p.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.FileUpload)
                .WithMany(f => f.CaptainVehiclePhotos)
                .HasForeignKey(p => p.FileUploadId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.ReplacesPhoto)
                  .WithMany()
                  .HasForeignKey(p => p.ReplacesPhotoId)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}