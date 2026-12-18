namespace FuelSupply.Core.Sensors;

public class LevelSensor : AnalogSensor
{
    public LevelSensor(string name) : base(name, 0, 100, "%") { }
}
