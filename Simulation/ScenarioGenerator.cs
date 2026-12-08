
using DeliverySimulator.Models;

namespace DeliverySimulator.Simulation;

public static class ScenarioGenerator
{
    public static DeliveryScenario[] Generate(int count, int seed)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count),
                "La cantidad de simulaciones debe ser mayor que cero.");
        }

        Random random = new(seed);

        DeliveryScenario[] scenarios = new DeliveryScenario[count];

        for (int i = 0; i < count; i++)
        {
            byte traffic1 = (byte)random.Next(0, 100);
            byte traffic2 = (byte)random.Next(0, 100);
            byte traffic3 = (byte)random.Next(0, 100);

            scenarios[i] = new DeliveryScenario(
                traffic1,
                traffic2,
                traffic3);
        }

        return scenarios;
    }
}
