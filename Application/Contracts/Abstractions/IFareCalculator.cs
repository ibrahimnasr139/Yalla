namespace Application.Contracts.Abstractions
{
    public interface IFareCalculator
    {
        bool IsWithinDeliveryRange(int distanceMeters);
        int CalculateDeliveryFare(int distanceMeters);
        int CalculateRideFare(VehicleType vehicleType, VehicleCategory? vehicleCategory, int distanceMeters, int durationSeconds);
    }
}