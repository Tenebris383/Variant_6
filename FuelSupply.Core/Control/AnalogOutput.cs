namespace FuelSupply.Core.Control;

public class AnalogOutput : Output
{
    public double Value { get; private set; }

    public AnalogOutput(string name) : base(name) { }

    public void SetValue(double value)
    {
        Value = Math.Clamp(value, 0, 100);
    }
}
