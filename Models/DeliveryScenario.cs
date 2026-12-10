


namespace DeliverySimulator.Models;

public readonly record struct DeliveryScenario
{
    public byte TrafficSegment1 { get; }
    public byte TrafficSegment2 { get; }
    public byte TrafficSegment3 { get; }

    public DeliveryScenario(
        byte trafficSegment1,
        byte trafficSegment2,
        byte trafficSegment3)
    {
        ValidateTraffic(trafficSegment1, nameof(trafficSegment1));
        ValidateTraffic(trafficSegment2, nameof(trafficSegment2));
        ValidateTraffic(trafficSegment3, nameof(trafficSegment3));

        TrafficSegment1 = trafficSegment1;
        TrafficSegment2 = trafficSegment2;
        TrafficSegment3 = trafficSegment3;
    }

    private static void ValidateTraffic(byte value, string name)
    {
        if (value > 99)
        {
            throw new ArgumentOutOfRangeException(
                name,
                "El valor del tráfico debe estar entre 0 y 99.");
        }
    }

    
}


public struct SimulationResult
{
    public long Count;
    public long TotalSec;

    public int MinimumSec ;
    public int MaximumSecs;

    public long UpTo30Minute;
    public long Over45Minute;

}