namespace Lab3;

public abstract class Sensor
{
    public string Name { get; }
    public double Value { get; protected set; }

    protected Sensor(string name)
    {
        Name = name;
    }

    public abstract void ReadValue();
}
