using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistanceCalc.Api.Tests
{
    public class DistanceController_Tests
    {
        private readonly HttpClient _client;

        public DistanceController_Tests()
        {
            _client = ClientBuilder.OpenWeatherClientFactory();
        }
    }
}
