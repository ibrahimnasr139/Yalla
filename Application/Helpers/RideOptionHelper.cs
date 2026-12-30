namespace Application.Helpers
{
    public static class RideOptionHelper
    {
        public static bool TryGetVehicleSelection(string optionId, out VehicleType vehicleType, out VehicleCategory? vehicleCategory)
        {
            (vehicleType, vehicleCategory) = optionId switch
            {
                "CAR_ECONOMY" => (VehicleType.CAR, (VehicleCategory?)VehicleCategory.ECONOMY),
                "CAR_COMFORT" => (VehicleType.CAR, (VehicleCategory?)VehicleCategory.COMFORT),
                "MOTORCYCLE" => (VehicleType.MOTORCYCLE, (VehicleCategory?)null),
                "SCOOTER" => (VehicleType.SCOOTER, (VehicleCategory?)null),
                _ => (default(VehicleType), (VehicleCategory?)null)
            };

            return optionId is "CAR_ECONOMY" or "CAR_COMFORT" or "MOTORCYCLE" or "SCOOTER";
        }

        public static string GetOptionId(VehicleType vehicleType, VehicleCategory? vehicleCategory)
        {
            return vehicleType switch
            {
                VehicleType.CAR when vehicleCategory == VehicleCategory.ECONOMY => "CAR_ECONOMY",
                VehicleType.CAR when vehicleCategory == VehicleCategory.COMFORT => "CAR_COMFORT",
                VehicleType.MOTORCYCLE => "MOTORCYCLE",
                VehicleType.SCOOTER => "SCOOTER",
                _ => throw new ArgumentException("Invalid vehicle category.")
            };
        }
    }
}
