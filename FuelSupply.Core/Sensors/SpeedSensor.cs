namespace FuelSupply.Core.Sensors;

public class SpeedSensor : AnalogSensor
{
    public SpeedSensor(string name) : base(name, 0, 3000, "rpm") { }
}
