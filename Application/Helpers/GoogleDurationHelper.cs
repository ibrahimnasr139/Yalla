using System.Globalization;

namespace Application.Helpers
{
    public static class GoogleDurationHelper
    {
        public static bool TryParse(string duration, out int seconds)
        {
            seconds = 0;
            if (string.IsNullOrWhiteSpace(duration) || !duration.EndsWith('s'))
                return false;

            var numericPart = duration[..^1];
            if (!double.TryParse(numericPart, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ||
                !double.IsFinite(value) || value < 0 || value > int.MaxValue)
                return false;

            seconds = (int)Math.Ceiling(value);
            return true;
        }
    }
}