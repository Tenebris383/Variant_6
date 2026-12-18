namespace Lab3;

public class DiscreteOutput : Output
{
    public bool Value { get; private set; }

    public DiscreteOutput(string name) : base(name) { }

    public void SetValue(bool value)
    {
        Value = value;
    }
}
