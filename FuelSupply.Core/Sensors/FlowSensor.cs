namespace FuelSupply.Core.Sensors;

public class FlowSensor : AnalogSensor
{
    public FlowSensor(string name) : base(name, 0, 100, "L/min") { }
}
