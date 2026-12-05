namespace Infrastructure.Persistence.Configurations
{
    internal sealed class OrderAttachmentConfiguration : IEntityTypeConfiguration<OrderAttachment>
    {
        public void Configure(EntityTypeBuilder<OrderAttachment> builder)
        {
            builder.HasOne(x => x.File)
                .WithMany(f => f.OrderAttachments)
                .HasForeignKey(x => x.FileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Order)
                .WithMany(x => x.OrderAttachments)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.OrderId);

            builder.HasIndex(x => x.FileId);
        }
    }
}