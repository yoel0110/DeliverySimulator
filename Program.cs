using DeliverySimulator.Models;

namespace DeliverySimulator;

public class Program
{
    public static void Main(string[] args)
    {
        DeliveryScenario scenario1 = new DeliveryScenario(12, 2, 4);
        DeliveryScenario scenario2 = new DeliveryScenario(12, 1, 3);
        DeliveryScenario scenario3 = new DeliveryScenario(120, 1, 3);


        Console.WriteLine(scenario1 == scenario2);
    }
}