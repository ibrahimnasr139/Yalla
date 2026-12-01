namespace Application.Helpers
{
    public static class IsValidLocationHelper
    {
        public static bool IsValidLocation(double lat, double lng) =>
            double.IsFinite(lat) && double.IsFinite(lng) && lat is >= -90 and <= 90 && lng is >= -180 and <= 180;
    }
}