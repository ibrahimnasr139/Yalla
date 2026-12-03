namespace Application.Contracts.Abstractions
{
    public interface IVehicleTypeCalculator
    {
        VehicleType Calculate(PackageSize packageSize, int quantity);
    }
}