using Application.Contracts.Abstractions;
using Domain.Enums;

namespace Infrastructure.Services
{
    internal sealed class VehicleTypeCalculator : IVehicleTypeCalculator
    {
        public VehicleType Calculate(PackageSize packageSize, int quantity)
        {
            return packageSize switch
            {
                PackageSize.SMALL when quantity < 2 => VehicleType.BICYCLE,
                PackageSize.SMALL => VehicleType.MOTORCYCLE,
                PackageSize.MEDIUM when quantity < 3 => VehicleType.MOTORCYCLE,
                _ => VehicleType.CAR
            };
        }
    }
}