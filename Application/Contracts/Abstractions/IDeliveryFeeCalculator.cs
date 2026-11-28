namespace Application.Contracts.Abstractions
{
    public interface IDeliveryFeeCalculator
    {
        bool IsWithinDeliveryRange(int distanceMeters);
        decimal Calculate(int distanceMeters);
    }
}