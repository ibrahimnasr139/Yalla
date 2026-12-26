namespace Application.Helpers
{
    public static class HaversineDistanceHelper
    {
        private const double EarthRadiusMeters = 6_371_000;
        public static double CalculateDistanceMeters(double latitude1, double longitude1, double latitude2, double longitude2)
        {
            var lat1 = latitude1 * Math.PI / 180;
            var lon1 = longitude1 * Math.PI / 180;
            var lat2 = latitude2 * Math.PI / 180;
            var lon2 = longitude2 * Math.PI / 180;

            var deltaLat = lat2 - lat1;
            var deltaLon = lon2 - lon1;

            var a =
                Math.Pow(Math.Sin(deltaLat / 2), 2) +
                Math.Cos(lat1) *
                Math.Cos(lat2) *
                Math.Pow(Math.Sin(deltaLon / 2), 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return EarthRadiusMeters * c;
        }
    }
}