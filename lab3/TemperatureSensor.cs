namespace Lab3;

public class TemperatureSensor : AnalogSensor
{
    public TemperatureSensor(string name) : base(name, 0, 80, "°C") { }
}
