namespace IoTAirMonitor.Models
{
    public class SensorData
    {
        public int Id { get; set; }
        public string SensorName { get; set; }
        public double Value { get; set; }
        public DateTime TimeStamp { get; set; }
    }
}
