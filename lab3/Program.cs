using Lab3;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        FuelSupplySystem system = new();

        var level = new LevelSensor("Fuel level");
        var temperature = new TemperatureSensor("Fuel temperature");
        var pressureBefore = new PressureSensor("Pressure after pump");
        var pressureAfter = new PressureSensor("Pressure after filter");
        var flow = new FlowSensor("Fuel flow");
        var speed = new SpeedSensor("Pump speed");
        var position = new ValvePositionSensor("Control valve position");
        var pumpState = new DiscreteSensor("Pump state");
        var valveState = new DiscreteSensor("Shutoff valve state");

        system.Sensors.AddRange(new Sensor[]
        {
            level, temperature, pressureBefore, pressureAfter, flow,
            speed, position, pumpState, valveState
        });

        if (args.Contains("--self-test"))
        {
            SelfTest(system);
            return;
        }

        // Demonstrate simulated commands independently of random sensor readings.
        system.Start();
        system.Pump.SetValue(true);
        system.PumpSpeed.SetValue(60);
        system.ValvePosition.SetValue(50);
        system.ShutoffValve.SetValue(true);

        system.Monitor();

        Console.WriteLine("=== Fuel supply system: simulation ===");
        Console.WriteLine("\nInputs:");
        foreach (var sensor in system.Sensors)
        {
            if (sensor is AnalogSensor analog)
                Console.WriteLine($"{analog.Name}: {analog.Value:F2} {analog.Unit}");
            else if (sensor is DiscreteSensor discrete)
                Console.WriteLine($"{discrete.Name}: {(discrete.State ? "ON" : "OFF")}");
        }

        Console.WriteLine("\nOutputs:");
        foreach (var output in system.Outputs)
        {
            if (output is AnalogOutput analog)
                Console.WriteLine($"{analog.Name}: {analog.Value:F2} %");
            else if (output is DiscreteOutput discrete)
                Console.WriteLine($"{discrete.Name}: {(discrete.Value ? "ON" : "OFF")}");
        }

        Console.WriteLine($"\nSystem running: {system.IsRunning}");
        system.Stop();
    }

    private static void SelfTest(FuelSupplySystem system)
    {
        for (int i = 0; i < 100; i++)
        {
            system.Monitor();
            foreach (var sensor in system.Sensors)
            {
                if (sensor is AnalogSensor a && (a.Value < a.MinValue || a.Value > a.MaxValue))
                    throw new Exception("Analog sensor range failed.");
                if (sensor is DiscreteSensor d && d.Value != 0 && d.Value != 1)
                    throw new Exception("Discrete sensor state failed.");
            }
        }

        system.PumpSpeed.SetValue(120);
        if (system.PumpSpeed.Value != 100)
            throw new Exception("Analog output limit failed.");

        system.Pump.SetValue(true);
        if (!system.Pump.Value)
            throw new Exception("Discrete output test failed.");

        system.Start();
        if (!system.IsRunning)
            throw new Exception("Start test failed.");
        system.Stop();
        if (system.IsRunning)
            throw new Exception("Stop test failed.");

        Console.WriteLine("All self-tests passed.");
    }
}
