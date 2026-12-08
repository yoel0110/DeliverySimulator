using DeliverySimulator.Models;
using DeliverySimulator.Simulation;

namespace DeliverySimulator;

public class Program
{
    private const int totalSimulation = 50;
    private const int seed = 12345;

    public static void Main(string[] args)
    {
        DeliveryScenario[] scenarios = ScenarioGenerator.Generate(totalSimulation, seed);

        Console.WriteLine("ESCENARIOS GENERADOS");

        for (int i = 0; i < scenarios.Length; i++)
        {
            Console.WriteLine(
                $"Entrega {i + 1}: " +
                $"{scenarios[i].TrafficSegment1}, " +
                $"{scenarios[i].TrafficSegment2}, " +
                $"{scenarios[i].TrafficSegment3}");
        }
    }
}