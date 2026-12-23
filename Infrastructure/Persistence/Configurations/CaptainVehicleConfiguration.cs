namespace Infrastructure.Persistence.Configurations
{
    public sealed class CaptainVehicleConfiguration : IEntityTypeConfiguration<CaptainVehicle>
    {
        public void Configure(EntityTypeBuilder<CaptainVehicle> builder)
        {
            builder.Property(cv => cv.PlateNumber)
                .HasMaxLength(20)
                .IsRequired();

            builder.HasIndex(cv => cv.PlateNumber)
                .IsUnique();

            builder.HasOne(cv => cv.Captain)
                .WithOne(c => c.Vehicle)
                .HasForeignKey<CaptainVehicle>(cv => cv.CaptainId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}