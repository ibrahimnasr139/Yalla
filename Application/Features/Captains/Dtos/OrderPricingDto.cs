namespace Application.Features.Captains.Dtos
{
    public sealed class OrderPricingDto
    {
        public int? AgreedFarePiastres { get; set; }
        public int? CommissionRateBasisPoints { get; set; }
        public int? CaptainNetPiastres { get; set; }
        public int? CashToCollectPiastres { get; set; }
        public CollectAt? CollectAt { get; set; }
        public int? CommissionPiastres { get; set; }
        public int? CollectedPiastres { get; set; }
        public int? TipPiastres { get; set; }
    }
}