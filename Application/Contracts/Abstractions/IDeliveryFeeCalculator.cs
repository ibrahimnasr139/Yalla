namespace Application.Contracts.Abstractions
{
    public interface IDeliveryFeeCalculator
    {
        bool IsWithinDeliveryRange(int distanceMeters);
        int Calculate(int distanceMeters);
    }
}