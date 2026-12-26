using Application.Contracts.Geographic;
using H3.Algorithms;
using H3.Extensions;
using NetTopologySuite.Geometries;

namespace Infrastructure.Services.Geographic
{
    internal sealed class H3SearchService : IH3SearchService
    {
        public string GetCellId(double latitude, double longitude, int resolution)
        {
            if (resolution is < 0 or > 15)
                throw new ArgumentOutOfRangeException(nameof(resolution));

            var coordinate = new Coordinate(longitude, latitude);
            var cellIndex = coordinate.ToH3Index(resolution);
            return cellIndex.ToString();
        }
        public IReadOnlyCollection<string> GetCellsCoveringRadius(double latitude, double longitude, double radiusMeters, int resolution)
        {
            if (radiusMeters <= 0)
                throw new ArgumentOutOfRangeException(nameof(radiusMeters));

            if (resolution is < 0 or > 15)
                throw new ArgumentOutOfRangeException(nameof(resolution));

            const double coverageBufferMeters = 500;
            const int numberOfVertices = 64;
            const double earthRadiusMeters = 6_371_000;

            var coverageRadiusMeters = radiusMeters + coverageBufferMeters;

            var centerLatitudeRadians = latitude * Math.PI / 180;
            var centerLongitudeRadians = longitude * Math.PI / 180;

            var angularDistance = coverageRadiusMeters / earthRadiusMeters;

            var coordinates = new Coordinate[numberOfVertices + 1];

            for (var i = 0; i < numberOfVertices; i++)
            {
                var bearing = 2 * Math.PI * i / numberOfVertices;

                var destinationLatitude = Math.Asin(
                    Math.Sin(centerLatitudeRadians) * Math.Cos(angularDistance) +
                    Math.Cos(centerLatitudeRadians) * Math.Sin(angularDistance) * Math.Cos(bearing));

                var destinationLongitude = centerLongitudeRadians + Math.Atan2(
                    Math.Sin(bearing) * Math.Sin(angularDistance) * Math.Cos(centerLatitudeRadians),
                    Math.Cos(angularDistance) -
                    Math.Sin(centerLatitudeRadians) * Math.Sin(destinationLatitude));


                coordinates[i] = new Coordinate((destinationLongitude * 180 / Math.PI), (destinationLatitude * 180 / Math.PI));
            }

            coordinates[numberOfVertices] = coordinates[0];

            var geometryFactory = new GeometryFactory();

            var polygon = geometryFactory.CreatePolygon(coordinates);

            return polygon
                .Fill(resolution)
                .Select(cell => cell.ToString())
                .Distinct()
                .ToArray();
        }
    }
}