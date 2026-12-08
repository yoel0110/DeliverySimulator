using DeliverySimulator.Models;
using DeliverySimulator.Simulation;

namespace DeliverySimulator;

public class Program
{
    private const int totalSimulation = 5;
    private const int seed = 12345;


    private const int Segment1BaseSeconds = 480;
    private const int Segment2BaseSeconds = 720;
    private const int Segment3BaseSeconds = 300;


    public static void Main(string[] args)
    {
        //DeliveryScenario[] scenarios = ScenarioGenerator.Generate(totalSimulation, seed);

        //Console.WriteLine("ESCENARIOS GENERADOS");

        //for (int i = 0; i < scenarios.Length; i++)
        //{
        //    Console.WriteLine($"{CalculateScenario(scenarios[i])}");
        //}

        DeliveryScenario scenario = new(8, 12, 5);
        Console.WriteLine(CalculateScenario(scenario));

    }

    public static int CalculateScenario(DeliveryScenario scenario)
    {
        int segment1 = CalculateScenarioSegment(Segment1BaseSeconds,scenario.TrafficSegment1);

        int segment2 = CalculateScenarioSegment(Segment2BaseSeconds, scenario.TrafficSegment2);

        int segment3 = CalculateScenarioSegment(Segment3BaseSeconds,
            scenario.TrafficSegment3);

        Console.WriteLine($"{nameof(segment1)} - {segment1}");
        Console.WriteLine($"{nameof(segment2)} - {segment2}");
        Console.WriteLine($"{nameof(segment3)}- {segment3}");
        var total = segment1 + segment2 + segment3;

        return total;
    }

    private static int CalculateScenarioSegment(int baseSeconds, byte traffic)
    {
        return traffic switch
        {
            <= 59 => baseSeconds,
            <= 89 => baseSeconds + (baseSeconds / 2),
            <= 99 => baseSeconds * 2,
            _ => throw new ArgumentOutOfRangeException(nameof(traffic))
        };
    }

   
}