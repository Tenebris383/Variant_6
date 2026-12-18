using FuelSupply.Core;
using FuelSupply.Core.Sensors;
using MQTTnet;
using System.Text.Json;

public class Program
{
    private record SensorConfiguration(Sensor Sensor, string Topic, string Unit);

    public static async Task Main(string[] args)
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

        const string prefix = "fuelSupply/1/sensors/";
        SensorConfiguration[] sensors =
        {
            new(level, prefix + "level", level.Unit),
            new(temperature, prefix + "temperature", temperature.Unit),
            new(pressureBefore, prefix + "pressure/afterPump", pressureBefore.Unit),
            new(pressureAfter, prefix + "pressure/afterFilter", pressureAfter.Unit),
            new(flow, prefix + "flow", flow.Unit),
            new(speed, prefix + "pump/speed", speed.Unit),
            new(position, prefix + "controlValve/position", position.Unit),
            new(pumpState, prefix + "pump/state", ""),
            new(valveState, prefix + "shutoffValve/state", "")
        };

        // Connect to the local Mosquitto broker.
        var factory = new MqttClientFactory();
        using var mqttClient = factory.CreateMqttClient();
        var options = new MqttClientOptionsBuilder()
            .WithTcpServer("127.0.0.1", 1883)
            .Build();

        await mqttClient.ConnectAsync(options);
        Console.WriteLine("Connected to MQTT broker.");

        system.Start();
        try
        {
            for (int iteration = 1; iteration <= 10; iteration++)
            {
                Console.WriteLine($"Cycle {iteration}/10");

                foreach (var configuration in sensors)
                {
                    configuration.Sensor.ReadValue();

                    string payload = JsonSerializer.Serialize(new
                    {
                        value = Math.Round(configuration.Sensor.Value, 2),
                        unit = configuration.Unit,
                        measuredAtUtc = DateTimeOffset.UtcNow
                    });

                    var message = new MqttApplicationMessageBuilder()
                        .WithTopic(configuration.Topic)
                        .WithPayload(payload)
                        .Build();

                    await mqttClient.PublishAsync(message);
                    Console.WriteLine($"{configuration.Topic} {payload}");
                }

                if (iteration < 10)
                    await Task.Delay(TimeSpan.FromSeconds(2));
            }
        }
        finally
        {
            system.Stop();
            if (mqttClient.IsConnected)
                await mqttClient.DisconnectAsync();
        }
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
