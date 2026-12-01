using Application.Contracts.Abstractions;

namespace Infrastructure.Services
{
    public sealed class DeliveryFeeCalculator : IDeliveryFeeCalculator
    {
        private const int MinimumFeePiastres = 3_000;
        private const int AdditionalKilometerFeePiastres = 500;
        private const int IncludedDistanceMeters = 2_000;
        private const int MaximumDistanceMeters = 10_000;

        public bool IsWithinDeliveryRange(int distanceMeters)
        {
            return distanceMeters >= 0 && distanceMeters <= MaximumDistanceMeters;
        }
        public int Calculate(int distanceMeters)
        {
            var additionalMeters = Math.Max(0, distanceMeters - IncludedDistanceMeters);

            var additionalKilometers = (int)Math.Ceiling(additionalMeters / 1000m);

            return MinimumFeePiastres + (additionalKilometers * AdditionalKilometerFeePiastres);
        }
    }
}