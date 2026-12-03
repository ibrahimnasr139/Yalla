namespace Application.Contracts.Abstractions
{
    public interface IETACalculator
    {
        (int EtaMinSeconds, int EtaMaxSeconds) Calculate(int googleDurationSeconds);
    }
}