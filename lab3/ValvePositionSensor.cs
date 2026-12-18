namespace Lab3;

public class ValvePositionSensor : AnalogSensor
{
    public ValvePositionSensor(string name) : base(name, 0, 100, "%") { }
}
