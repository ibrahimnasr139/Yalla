using Application.Contracts.Abstractions;

namespace Infrastructure.Services
{
    public sealed class DeliveryFeeCalculator : IDeliveryFeeCalculator
    {
        private const decimal MinimumFee = 30m;
        private const decimal AdditionalKilometerFee = 5m;
        private const int IncludedDistanceMeters = 2_000;
        private const int MaximumDeliveryDistanceMeters = 10_000;
        public bool IsWithinDeliveryRange(int distanceMeters)
        {
            return distanceMeters >= 0 && distanceMeters <= MaximumDeliveryDistanceMeters;
        }
        public decimal Calculate(int distanceMeters)
        {
            if (distanceMeters < 0)
                throw new ArgumentOutOfRangeException(nameof(distanceMeters), "المسافة لا يمكن أن تكون سالبة.");

            if (!IsWithinDeliveryRange(distanceMeters))
                throw new InvalidOperationException("المكان خارج نطاق التوصيل المسموح به.");

            var additionalMeters = Math.Max(0, distanceMeters - IncludedDistanceMeters);

            var additionalKilometers = (int)Math.Ceiling(additionalMeters / 1000m);

            return MinimumFee + (additionalKilometers * AdditionalKilometerFee);
        }
    }
}