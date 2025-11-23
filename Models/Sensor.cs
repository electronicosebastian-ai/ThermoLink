namespace ThermoLink.Models
{
    public class Sensor
    {
        public int Id {get; set;}
        public required string Name {get; set;}
        public double CurrentValue {get; set;}

    }
}