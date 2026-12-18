namespace FuelSupply.Core.Sensors;

public abstract class AnalogSensor : Sensor
{
    public double MinValue { get; }
    public double MaxValue { get; }
    public string Unit { get; }

    protected AnalogSensor(string name, double minValue, double maxValue, string unit)
        : base(name)
    {
        MinValue = minValue;
        MaxValue = maxValue;
        Unit = unit;
    }

    public override void ReadValue()
    {
        Value = MinValue + Random.Shared.NextDouble() * (MaxValue - MinValue);
    }
}
