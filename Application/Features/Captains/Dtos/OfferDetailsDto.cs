using System.Text.Json.Serialization;

namespace Application.Features.Captains.Dtos
{
    public sealed class OfferDetailsDto
    {
        //public VehicleType VehicleType { get; set; }
        //public string? PassengerNote { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public VehicleType? VehicleType { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? PassengerNote { get; set; }

        // PARCEL
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public PackageType? PackageType { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public PackageSize? PackageSize { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Description { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Quantity { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? IsFragile { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? DeclaredValuePiastres { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public PaidBy? PaidBy { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? DeliveryNotes { get; set; }

        // STORE_DELIVERY
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? StoreName { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<OfferDeliveryItemDto>? Items { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public SourceType? Source { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? EstimatedItemsAmountPiastres { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? CustomerInstructions { get; set; }
    }
    public sealed class OfferDeliveryItemDto
    {
        public string Name { get; set; } = null!;
        public decimal Quantity { get; set; }
        public string? Unit { get; set; }
        public string? Details { get; set; }
    }
}