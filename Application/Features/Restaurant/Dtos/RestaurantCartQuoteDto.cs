namespace Application.Features.Restaurant.Dtos
{
    public sealed class RestaurantCartQuoteDto
    {
        public int ItemsSubtotalPiastres { get; set; }
        public int DiscountTotalPiastres { get; set; }
        public int ItemsTotalPiastres { get; set; }
        public int DeliveryFeePiastres { get; set; }
        public int TotalPiastres { get; set; }
        public int EtaMin { get; set; }
        public int EtaMax { get; set; }
        public int DistanceMeters { get; set; }
        public bool FreeDelivery { get; set; }
        public bool CanCheckout { get; set; }
    }
}