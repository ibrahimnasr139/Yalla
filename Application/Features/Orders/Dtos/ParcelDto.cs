namespace Application.Features.Orders.Dtos
{
    public sealed class ParcelDto
    {
        public int ShippingFeePiastres { get; set; }
        public int EtaMin { get; set; }
        public int EtaMax { get; set; }
        public int DistanceMeters { get; set; }
        public VehicleType VehicleType { get; set; }
    }
}