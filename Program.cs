using DeliverySimulator.Models;
using DeliverySimulator.Simulation;
using System.Diagnostics;
using System.Numerics;

namespace DeliverySimulator;

public struct Results
{
    public SimulationResult SimulationResult_Sec;
    public SimulationResult SimulationResult_Paralel;
    public double SpeedUp;
    public double Eficciency;
    public double Ts;
    public double Tp;

    public bool Coinciden;
}

public class Program
{
    private const int totalSimulation = 10_000;//1_000_000_000;
    private const int seed = 123456;
    private const int totalMediciones = 5;

    private static int processors = 1;

    private const int Segment1BaseSeconds = 480;
    private const int Segment2BaseSeconds = 720;
    private const int Segment3BaseSeconds = 300;

    public static void Main(string[] args)
    {
        processors = Environment.ProcessorCount;

        if (totalMediciones < 5)
            throw new ArgumentException("Se requiere realizar al menos 5 mediciones");

        Results[] simulationResults = new Results[totalMediciones];

        Stopwatch stopwatch = new Stopwatch();
        var sc = ScenarioGenerator.Generate(totalSimulation, seed);

        //Calentamiento
        ScenarioProcessingSecuencial(sc);
        ScenarioProcessingParalelo(sc);

        for (int i = 0; i < totalMediciones; i++)
        {

            simulationResults[i] = new();

            stopwatch.Restart();
            simulationResults[i].SimulationResult_Sec = ScenarioProcessingSecuencial(sc);
            stopwatch.Stop();
            var ts = stopwatch.Elapsed.TotalMilliseconds;

            stopwatch.Restart();
            simulationResults[i].SimulationResult_Paralel = ScenarioProcessingParalelo(sc);
            stopwatch.Stop();
            var tp = stopwatch.Elapsed.TotalMilliseconds; ;

            simulationResults[i].Ts = ts;
            simulationResults[i].Tp = tp;

            simulationResults[i].SpeedUp = ts / tp;
            simulationResults[i].Eficciency = (simulationResults[i].SpeedUp / processors) * 100;

            simulationResults[i].Coinciden = ValidateResult(
                simulationResults[i].SimulationResult_Paralel,
                simulationResults[i].SimulationResult_Sec);

        }

        double[] sequentialTimes = simulationResults
                                                .Select(x => x.Ts)
                                                .ToArray();

        double[] parallelTimes = simulationResults
                                            .Select(x => x.Tp)
                                            .ToArray();

        //Res paralelo
        long[] parallelCounts = simulationResults
            .Select(x => x.SimulationResult_Paralel.Count)
            .ToArray();

        long[] parallelTotalSecs = simulationResults
            .Select(x => x.SimulationResult_Paralel.TotalSec)
            .ToArray();

        int[] parallelMinimumSecs = simulationResults
                                        .Select(x => x.SimulationResult_Paralel.MinimumSec)
                                        .ToArray();

        int[] parallelMaximumSecs = simulationResults
                                        .Select(x => x.SimulationResult_Paralel.MaximumSecs)
                                        .ToArray();

        long[] parallelUpTo30Minutes = simulationResults
                                        .Select(x => x.SimulationResult_Paralel.UpTo30Minute)
                                        .ToArray();

        long[] parallelOver45Minutes = simulationResults
                                        .Select(x => x.SimulationResult_Paralel.Over45Minute)
                                        .ToArray();


        double parallelCountMedian = CalcularMedian(parallelCounts);
        double parallelTotalSecMedian = CalcularMedian(parallelTotalSecs);
        double parallelMinimumMedian = CalcularMedian(parallelMinimumSecs);
        double parallelMaximumMedian = CalcularMedian(parallelMaximumSecs);
        double parallelUpTo30Median = CalcularMedian(parallelUpTo30Minutes);
        double parallelOver45Median = CalcularMedian(parallelOver45Minutes);

        //Secuenc
        long[] sequentialCounts = simulationResults
                                        .Select(x => x.SimulationResult_Sec.Count)
                                        .ToArray();

        long[] sequentialTotalSecs = simulationResults
                                        .Select(x => x.SimulationResult_Sec.TotalSec)
                                        .ToArray();

        int[] sequentialMinimumSecs = simulationResults
                                        .Select(x => x.SimulationResult_Sec.MinimumSec)
                                        .ToArray();

        int[] sequentialMaximumSecs = simulationResults
                                        .Select(x => x.SimulationResult_Sec.MaximumSecs)
                                        .ToArray();

        long[] sequentialUpTo30Minutes = simulationResults
                                            .Select(x => x.SimulationResult_Sec.UpTo30Minute)
                                            .ToArray();

        long[] sequentialOver45Minutes = simulationResults
                                            .Select(x => x.SimulationResult_Sec.Over45Minute)
                                            .ToArray();

        double sequentialCountMedian = CalcularMedian(sequentialCounts);
        double sequentialTotalSecMedian = CalcularMedian(sequentialTotalSecs);
        double sequentialMinimumMedian = CalcularMedian(sequentialMinimumSecs);
        double sequentialMaximumMedian = CalcularMedian(sequentialMaximumSecs);
        double sequentialUpTo30Median = CalcularMedian(sequentialUpTo30Minutes);
        double sequentialOver45Median = CalcularMedian(sequentialOver45Minutes);

        double medianSequential = CalcularMedian(sequentialTimes);
        double medianParallel = CalcularMedian(parallelTimes);


        double speedUp = medianSequential / medianParallel;
        double efficiency = (speedUp / processors) * 100;



        Console.WriteLine($"Cantidad de simulaciones: {totalSimulation}");
        Console.WriteLine($"Cantidad de mediciones: {totalMediciones}");
        Console.WriteLine($"Procesadores: {processors}");
        Console.WriteLine($"Mediana secuencial: {medianSequential:F2} ms");
        Console.WriteLine($"Mediana paralela: {medianParallel:F2} ms");
        Console.WriteLine($"Speedup: {speedUp:F2}x");
        Console.WriteLine($"Eficiencia: {efficiency:F2}%");

        Console.WriteLine("\nValidacion de resultados");
        for (int i = 0; i < totalMediciones; i++)
        {
            Console.WriteLine(
                $"Medición {i + 1}: {(simulationResults[i].Coinciden ? "Correcta" : "Incorrecta")}");
        }

        Console.WriteLine(" Mediana de los resultr paralleslos ");

        Console.WriteLine($"Tiempo total: {parallelTotalSecMedian:N2} s");
        Console.WriteLine($"Minimo: {parallelMinimumMedian:N2} s");
        Console.WriteLine($"Maximo: {parallelMaximumMedian:N2} s");
        Console.WriteLine($"Hasta 30 minutos: {parallelUpTo30Median:N0}");
        Console.WriteLine($"Mas de 45 minutos: {parallelOver45Median:N0}");

        Console.WriteLine("\n Mediana de los resultr secuenciales ");

        Console.WriteLine($"Tiempo total: {sequentialTotalSecMedian:N2} s");
        Console.WriteLine($"Mnimo: {sequentialMinimumMedian:N2} s");
        Console.WriteLine($"Maximo: {sequentialMaximumMedian:N2} s");
        Console.WriteLine($"Hasta 30 minutos: {sequentialUpTo30Median:N0}");
        Console.WriteLine($"Mas de 45 minutos: {sequentialOver45Median:N0}");
    }


    static double CalcularMedian<T>(T[] values) where T : INumber<T>
    {

        T[] sorted = values.Order().ToArray();

        int middle = sorted.Length / 2;

        if (sorted.Length % 2 == 0)
        {
            return double.CreateChecked(
                sorted[middle - 1] + sorted[middle]
            ) / 2.0;
        }

        return double.CreateChecked(sorted[middle]);
    }

    public static bool ValidateResult(SimulationResult simulationResult1, SimulationResult simulationResult2)
    {
        bool isValido = simulationResult1.Count == simulationResult2.Count && simulationResult1.TotalSec == simulationResult2.TotalSec &&
            simulationResult1.MinimumSec == simulationResult2.MinimumSec && simulationResult1.MaximumSecs == simulationResult2.MaximumSecs &&
            simulationResult1.UpTo30Minute == simulationResult2.UpTo30Minute && simulationResult1.Over45Minute == simulationResult2.Over45Minute;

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


        Parallel.For<SimulationResult>(0, scenarios.Length, new ParallelOptions() { MaxDegreeOfParallelism = processors },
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