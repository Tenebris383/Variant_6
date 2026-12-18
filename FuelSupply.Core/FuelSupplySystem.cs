using FuelSupply.Core.Sensors;
using FuelSupply.Core.Control;

namespace FuelSupply.Core;

public class FuelSupplySystem
{
    public List<Sensor> Sensors { get; } = new();
    public List<Output> Outputs { get; } = new();

    public bool IsRunning { get; private set; }

    public DiscreteOutput Pump { get; } = new("Pump command");
    public AnalogOutput PumpSpeed { get; } = new("Pump speed command");
    public AnalogOutput ValvePosition { get; } = new("Control valve command");
    public DiscreteOutput ShutoffValve { get; } = new("Shutoff valve command");

    public FuelSupplySystem()
    {
        Outputs.AddRange(new Output[]
        {
            Pump, PumpSpeed, ValvePosition, ShutoffValve
        });
    }

    public void Start() => IsRunning = true;

    public void Stop() => IsRunning = false;

    public void Monitor()
    {
        foreach (var sensor in Sensors)
            sensor.ReadValue();
    }
}
