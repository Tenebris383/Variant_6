namespace FuelSupply.Core.Sensors;

public class ValvePositionSensor : AnalogSensor
{
    public ValvePositionSensor(string name) : base(name, 0, 100, "%") { }
}
