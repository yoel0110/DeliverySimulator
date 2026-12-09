using DeliverySimulator.Models;
using DeliverySimulator.Simulation;

namespace DeliverySimulator;

public class Program
{
    private const int totalSimulation = 100_000;
    private const int seed = 123456;

    private const int Segment1BaseSeconds = 480;
    private const int Segment2BaseSeconds = 720;
    private const int Segment3BaseSeconds = 300;

    public static void Main(string[] args)
    {
        var sc = ScenarioGenerator.Generate(totalSimulation, seed);

        Console.WriteLine("--------------------------------");
        Console.WriteLine("Paralelo");
        Console.WriteLine("--------------------------------");
        SimulationResult parallelResult =
            ScenarioProcessingParalelo(sc);
        DisplayResult(parallelResult);
        Console.WriteLine("\n");


        SimulationResult sequentialResult = ScenarioProcessingSecuencial(sc);
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Secuencial");
        Console.WriteLine("--------------------------------");
        DisplayResult(sequentialResult);
        Console.WriteLine("\n");

        Console.WriteLine("Validacion: ");
        bool resultsMatch = ValidateResult(sequentialResult, parallelResult);

    }

    public static bool ValidateResult( SimulationResult simulationResult1, SimulationResult simulationResult2)
    {
        bool isValido = simulationResult1.Count == simulationResult2.Count && simulationResult1.TotalSec == simulationResult2.TotalSec &&
            simulationResult1.MinimumSec == simulationResult2.MinimumSec && simulationResult1.MaximumSecs == simulationResult2.MaximumSecs &&
            simulationResult1.UpTo30Minute == simulationResult2.UpTo30Minute && simulationResult1.Over45Minute == simulationResult2.Over45Minute;

        if (isValido)
        {
            Console.WriteLine("Exito: los resultados son iguales");
        }
        else
        {
            Console.WriteLine("Error: los resultados no son iguales.");
        }

        return isValido;
    }
    public static void DisplayResult(SimulationResult result)
    {
        double averageMinute = (double)result.TotalSec / result.Count / 60;
        double percentageUpTo30 = (double)result.UpTo30Minute / result.Count * 100;
        double percentageOver45 = (double)result.Over45Minute / result.Count * 100;

        Console.WriteLine($"Total de entregas: {result.Count}");
        Console.WriteLine($"Tiempo Total en segundos: {result.TotalSec} segundos");
        Console.WriteLine($"Tiempo minimo: {result.MinimumSec} segundos");
        Console.WriteLine($"Tiempo maximo: {result.MaximumSecs} segundos");
        Console.WriteLine($"Tiempo promedio: {averageMinute:F2} minutes");
        Console.WriteLine("Entregas de hasta 30 minutos:");
        Console.WriteLine($"  Cantidad: {result.UpTo30Minute}");
        Console.WriteLine($"  Porcentaje: {percentageUpTo30:F2}%");

        Console.WriteLine("Entregas de más de 45 minutos:");
        Console.WriteLine($"  Cantidad: {result.Over45Minute}");
        Console.WriteLine($"  Porcentaje: {percentageOver45:F2}%");
    }


    public static SimulationResult ScenarioProcessingParalelo(DeliveryScenario[] scenarios)
    {
        SimulationResult simulationResult = new();
        object _locker = new object();


        Parallel.For<SimulationResult>(0, scenarios.Length,
            () => new SimulationResult(),
            (i, state, sm) =>
            {
                var result = CalculateScenario(scenarios[i]);
                sm = AddDelivery(sm, result);
                return sm;
            },
            sm =>
            {
                lock (_locker)
                {
                    simulationResult = CombinarResults(simulationResult, sm);
                }
            });

        return simulationResult;
    }

    public static SimulationResult ScenarioProcessingSecuencial(DeliveryScenario[] deliveryScenarios)
    {
        SimulationResult simulationResults = new SimulationResult();

        for (int i = 0; i < totalSimulation; i++)
        {
            var result = CalculateScenario(deliveryScenarios[i]);
            simulationResults = AddDelivery(simulationResults, result);
        }
        return simulationResults;
    }

    static SimulationResult CombinarResults(SimulationResult total, SimulationResult local)
    {
        if (local.Count == 0)
            return total;
        if (total.Count == 0)
            return local;

        total.Count += local.Count;
        total.TotalSec += local.TotalSec;

        total.MinimumSec = Math.Min(total.MinimumSec, local.MinimumSec);
        total.MaximumSecs = Math.Max(total.MaximumSecs, local.MaximumSecs);

        total.UpTo30Minute += local.UpTo30Minute;
        total.Over45Minute += local.Over45Minute;

        return total;
    }

    public static int CalculateScenario(DeliveryScenario scenario)
    {
        int segment1 = CalculateScenarioSegment(Segment1BaseSeconds, scenario.TrafficSegment1);

        int segment2 = CalculateScenarioSegment(Segment2BaseSeconds, scenario.TrafficSegment2);

        int segment3 = CalculateScenarioSegment(Segment3BaseSeconds, scenario.TrafficSegment3);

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

    static SimulationResult AddDelivery(SimulationResult result, int segundos)
    {
        result.Count++;
        result.TotalSec += segundos;

        if (result.Count == 1)
        {
            result.MinimumSec = segundos;
            result.MaximumSecs = segundos;
        }
        else
        {
            if (segundos < result.MinimumSec)
                result.MinimumSec = segundos;

            if (segundos > result.MaximumSecs)
                result.MaximumSecs = segundos;
        }

        if (segundos <= 1800)
            result.UpTo30Minute++;

        if (segundos > 2700)
            result.Over45Minute++;

        return result;
    }
}