using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DistanceCalc.Application.Interfaces.Persistence.DataServices.Distance.Queries;
using DistanceCalc.Domain;
using DistanceCalc.Infrastructure.Persistence.DataServices.Distance.Queries;
using Xunit;

namespace DistanceCalc.Infrastructure.Tests
{
    public class DistanceCalculatorDataServiceTests
    {
        private IDistanceCalculatorDataService _service;

        public DistanceCalculatorDataServiceTests()
        {
            _service = new DistanceCalculatorDataService();
        }

        [Theory]
        [InlineData(55.7558, 37.6173, 59.9343, 30.3351, 633.02)]
        [InlineData(51.5074, -0.1278, 40.7128, -74.0060, 5570.22)]
        [InlineData(0, 0, 0, 0, 0.0)]
        [InlineData(45, 45, 45, 45, 0.0)]
        [InlineData(90, 0, -90, 0, 20015.09)]
        [InlineData(0, 0, 0, 180, 20015.09)]
        [InlineData(34.0522, -118.2437, 34.0522, -118.2437, 0.0)]
        public async Task CalculateDistance_ShouldReturnCorrectDistance(double lat1, double lon1, double lat2, double lon2, double expectedKm)
        {
            var point1 = new Point { Latitude = lat1, Longitude = lon1 };
            var point2 = new Point { Latitude = lat2, Longitude = lon2 };

            var distance = await _service.ExecuteAsync(point1, point2);

            Assert.Equal(expectedKm, distance);
        }
    }
}
