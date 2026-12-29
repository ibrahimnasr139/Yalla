namespace Infrastructure.Persistence.Configurations
{
    internal sealed class DeliveryReceiptConfiguration : IEntityTypeConfiguration<DeliveryReceipt>
    {
        public void Configure(EntityTypeBuilder<DeliveryReceipt> builder)
        {
            builder.HasOne(dr => dr.StoreDeliveryOrder)
                .WithMany(sdo => sdo.DeliveryReceipts)
                .HasForeignKey(dr => dr.StoreDeliveryOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(dr => dr.FileUpload)
                .WithMany(fu => fu.DeliveryReceipts)
                .HasForeignKey(dr => dr.FileUploadId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}