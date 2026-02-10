using DistanceCalc.Application.Interfaces.Persistence.DataServices.Distance.Queries;
using DistanceCalc.Domain;

namespace DistanceCalc.Infrastructure.Persistence.DataServices.Distance.Queries
{
    public class DistanceCalculatorDataService : IDistanceCalculatorDataService
    {
        public async Task<double> ExecuteAsync(Point point1, Point point2, CancellationToken cancellationToken = default)
        {
            var distance = CalculateDistance(point1, point2);
            return distance;
        }

        /// <summary>
        /// Рассчитывает все парные расстояния между точками
        /// </summary>
        private Dictionary<(int, int), double> CalculateAllDistances(Point[] points)
        {
            var distances = new Dictionary<(int, int), double>();

            for (int i = 0; i < points.Length; i++)
            {
                for (int j = i + 1; j < points.Length; j++)
                {
                    double distance = CalculateDistance(points[i], points[j]);
                    distances.Add((i, j), distance);
                }
            }

            return distances;
        }

        /// <summary>
        /// Рассчитывает расстояние между двумя точками
        /// </summary>
        private double CalculateDistance(Point point1, Point point2)
        {
            const double EarthRadius = 6371;
            double lat1Rad = DegreesToRadians(point1.Latitude);
            double lon1Rad = DegreesToRadians(point1.Longitude);
            double lat2Rad = DegreesToRadians(point2.Latitude);
            double lon2Rad = DegreesToRadians(point2.Longitude);

            double deltaLat = lat2Rad - lat1Rad;
            double deltaLon = lon2Rad - lon1Rad;

            double a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                       Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                       Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            double distance = EarthRadius * c;

            return distance;
        }
        private double DegreesToRadians(double degrees)
        {
            return degrees * (Math.PI / 180);
        }
    }
}
