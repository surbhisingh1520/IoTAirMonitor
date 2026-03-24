
namespace IoTAirMonitor.Models
{
    public class AirQualityReading
    {
        public DateTime Timestamp { get; set; }
        public int AQI { get; set; }
        public double CO2 { get; set; }
        public double PM25 { get; set; }
    }
}
