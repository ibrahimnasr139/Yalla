namespace Application.Features.Orders.Dtos
{
    public sealed class DeliveryReceiptDto
    {
        public Guid Id { get; set; }
        public Guid FileUploadId { get; set; }
        public string Url { get; set; } = default!;
        public int AmountPiastres { get; set; }
        public DateTime PurchasedAt { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}