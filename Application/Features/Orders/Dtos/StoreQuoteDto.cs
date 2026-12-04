namespace Application.Features.Orders.Dtos
{
    public sealed class StoreQuoteDto
    {
        public int DeliveryFeePiastres { get; set; }
        public bool FreeDelivery { get; set; }
        public int EtaMin { get; set; }
        public int EtaMax { get; set; }
        public int DistanceMeters { get; set; }
    }
}