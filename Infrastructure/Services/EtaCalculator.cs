using Application.Contracts.Abstractions;

namespace Infrastructure.Services
{
    public sealed class EtaCalculator : IETACalculator
    {
        private const int EtaMinExtraSeconds = 0;
        private const int EtaMaxExtraSeconds = 600;
        public (int EtaMinSeconds, int EtaMaxSeconds) Calculate(int googleDurationSeconds)
        {
            return (googleDurationSeconds + EtaMinExtraSeconds, googleDurationSeconds + EtaMaxExtraSeconds);
        }
    }
}