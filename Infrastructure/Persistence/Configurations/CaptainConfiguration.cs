namespace Infrastructure.Persistence.Configurations
{
    public sealed class CaptainConfiguration : IEntityTypeConfiguration<Captain>
    {
        public void Configure(EntityTypeBuilder<Captain> builder)
        {
            builder.Property(c => c.Rating)
                .HasPrecision(3, 2)
                .HasDefaultValue(0m);

            builder.HasOne(c => c.User)
                .WithOne(u => u.Captain)
                .HasForeignKey<Captain>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}