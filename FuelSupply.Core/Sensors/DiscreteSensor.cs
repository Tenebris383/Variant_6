namespace FuelSupply.Core.Sensors;

public class DiscreteSensor : Sensor
{
    public bool State => Value == 1;

    public DiscreteSensor(string name) : base(name) { }

    public override void ReadValue()
    {
        Value = Random.Shared.Next(2);
    }
}
