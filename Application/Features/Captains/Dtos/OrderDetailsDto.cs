namespace Application.Features.Captains.Dtos
{
    public sealed class OrderDetailsDto
    {
        public VehicleType? VehicleType { get; set; }
        public string? PassengerNote { get; set; }
        public PackageType? PackageType { get; set; }
        public PackageSize? PackageSize { get; set; }
        public string? Description { get; set; }
        public int? Quantity { get; set; }
        public bool? IsFragile { get; set; }
        public int? DeclaredValuePiastres { get; set; }
        public PaidBy? PaidBy { get; set; }
        public string? DeliveryNotes { get; set; }
        public PassengerDto? Sender { get; set; }
        public PassengerDto? Receiver { get; set; }
        public string? StoreName { get; set; }
        public List<OfferDeliveryItemDto>? Items { get; set; }
        public string? Source { get; set; }
        public int? EstimatedItemsAmountPiastres { get; set; }
        public string? CustomerInstructions { get; set; }
        public PassengerDto? Customer { get; set; }
        public DeliveryReceiptSummaryDto? Receipt { get; set; }
    }
}