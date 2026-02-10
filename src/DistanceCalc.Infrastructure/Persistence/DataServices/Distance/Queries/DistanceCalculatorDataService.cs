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
        /// Рассчитывает расстояние между двумя точками
        /// результат округляю до 2х знаков после запятой
        /// </summary>
        private double CalculateDistance(Point point1, Point point2)
        {
            if (point1.Latitude == point2.Latitude && point1.Longitude == point2.Longitude)
            {
                return 0;
            }

            const double EarthRadius = 6371.0;
            double lat1Rad = DegreesToRadians(point1.Latitude);
            double lon1Rad = DegreesToRadians(point1.Longitude);
            double lat2Rad = DegreesToRadians(point2.Latitude);
            double lon2Rad = DegreesToRadians(point2.Longitude);

            double deltaLat = lat2Rad - lat1Rad;
            double deltaLon = lon2Rad - lon1Rad;

            double a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                       Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                       Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);
            a = Math.Min(1.0, Math.Max(0.0, a));
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            double distance = EarthRadius * c;

            return Math.Round(distance, 2);
        }
        private double DegreesToRadians(double degrees)
        {
            return degrees * (Math.PI / 180.0);
        }
    }
}
