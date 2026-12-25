namespace Application.Features.Captains.Dtos
{
    public sealed class PricingDto
    {
        public string Currency { get; set; } = "EGP";
        public int FarePiastres { get; set; }
        public int CommissionRateBasisPoints { get; set; } = 1_500;
        public int EstimatedCaptainNetPiastres { get; set; }
        public bool CanCounter { get; set; }
        public int? MinCounterFarePiastres { get; set; }
        public int? MaxCounterFarePiastres { get; set; }
    }
}