using Application.Contracts.Abstractions;
using Domain.Enums;

namespace Infrastructure.Services
{
    public sealed class FareCalculator : IFareCalculator
    {
        private const int MinimumFeePiastres = 3_000;
        private const int AdditionalKilometerFeePiastres = 500;
        private const int IncludedDistanceMeters = 2_000;
        private const int MaximumDistanceMeters = 10_000;
        private const int RidePricePerKilometerPiastres = 500;

        public bool IsWithinDeliveryRange(int distanceMeters)
        {
            return distanceMeters >= 0 && distanceMeters <= MaximumDistanceMeters;
        }
        public int CalculateDeliveryFare(int distanceMeters)
        {
            var additionalMeters = Math.Max(0, distanceMeters - IncludedDistanceMeters);

            var additionalKilometers = (int)Math.Ceiling(additionalMeters / 1000m);

            return MinimumFeePiastres + (additionalKilometers * AdditionalKilometerFeePiastres);
        }
        public int CalculateRideFare(VehicleType vehicleType, VehicleCategory? vehicleCategory, int distanceMeters, int durationSeconds)
        {
            var (baseFare, pricePerMinute) = (vehicleType, vehicleCategory) switch
            {
                (VehicleType.CAR, VehicleCategory.ECONOMY) => (2500, 75),
                (VehicleType.CAR, VehicleCategory.COMFORT) => (3500, 100),
                (VehicleType.MOTORCYCLE, _) => (1500, 50),
                (VehicleType.SCOOTER, _) => (1200, 50),
                _ => throw new ArgumentException("Invalid vehicle type or category.")
            };

            var distanceFare = distanceMeters / 1000m * RidePricePerKilometerPiastres;
            var timeFare = durationSeconds / 60m * pricePerMinute;
            var totalFare = baseFare + distanceFare + timeFare;

            return (int)Math.Ceiling(totalFare);
        }
    }
}