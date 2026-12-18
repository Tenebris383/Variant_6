namespace FuelSupply.Core.Sensors;

public class PressureSensor : AnalogSensor
{
    public PressureSensor(string name) : base(name, 0, 10, "bar") { }
}
