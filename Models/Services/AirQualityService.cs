
using IoTAirMonitor.Models;

namespace IoTAirMonitor.Services
{
    public class AirQualityService
    {
        private Random rand = new Random();

        public AirQualityReading GetReading()
        {
            return new AirQualityReading
            {
                Timestamp = DateTime.Now,
                AQI = rand.Next(50, 300),
                CO2 = Math.Round(rand.NextDouble() * 1000 + 300, 2),
                PM25 = Math.Round(rand.NextDouble() * 150, 2)
            };
        }
    }
}
