using ResManSim.Domain;
using ResManSim.Simulation;

namespace ResManSim.Tests;

internal static class Program
{
    private static int Main()
    {
        (string Name, Action Test)[] tests =
        {
            ("Сложение ресурсов", AddCombinesResources),
            ("Списание ресурсов", SubtractRemovesResources),
            ("Запрет списания при нехватке", SubtractRejectsInsufficientResources),
            ("Производство за день", AdvanceDayCollectsProduction),
            ("Оплаченное улучшение", UpgradeSpendsResourcesAndRaisesLevel),
            ("Отказ при нехватке ресурсов", UpgradeFailsAtomically),
            ("Проверка начального уровня", BuildingRejectsInvalidLevel)
        };

        int failed = 0;
        foreach ((string name, Action test) in tests)
        {
            try
            {
                test();
                Console.WriteLine($"PASS: {name}");
            }
            catch (Exception exception)
            {
                failed++;
                Console.WriteLine($"FAIL: {name}\n  {exception.Message}");
            }
        }

        Console.WriteLine($"\nРезультат: {tests.Length - failed}/{tests.Length} проверок пройдено.");
        return failed == 0 ? 0 : 1;
    }

    private static void AddCombinesResources()
    {
        ResourceBundle result = new ResourceBundle(10, 5, 2).Add(new ResourceBundle(3, 4, 5));
        Equal(new ResourceBundle(13, 9, 7), result);
    }

    private static void SubtractRemovesResources()
    {
        ResourceBundle result = new ResourceBundle(10, 5, 2).Subtract(new ResourceBundle(3, 4, 1));
        Equal(new ResourceBundle(7, 1, 1), result);
    }

    private static void SubtractRejectsInsufficientResources()
    {
        Throws<InvalidOperationException>(() =>
            new ResourceBundle(1, 1, 1).Subtract(new ResourceBundle(2, 0, 0)));
    }

    private static void AdvanceDayCollectsProduction()
    {
        var simulation = new SimulationState(
            ResourceBundle.Empty,
            new Building[] { new LumberMill("Лесопилка"), new Mine("Шахта"), new Farm("Ферма") });

        ResourceBundle produced = simulation.AdvanceDay();

        Equal(new ResourceBundle(3, 4, 5), produced);
        Equal(produced, simulation.Warehouse);
        Equal(1, simulation.ElapsedDays);
    }

    private static void UpgradeSpendsResourcesAndRaisesLevel()
    {
        var mine = new Mine("Шахта");
        var simulation = new SimulationState(new ResourceBundle(10, 0, 5), new[] { mine });

        bool upgraded = simulation.TryUpgrade(mine);

        Equal(true, upgraded);
        Equal(2, mine.Level);
        Equal(new ResourceBundle(4, 0, 3), simulation.Warehouse);
        Equal(new ResourceBundle(0, 8, 0), mine.Produce());
    }

    private static void UpgradeFailsAtomically()
    {
        var farm = new Farm("Ферма");
        ResourceBundle initial = new(1, 1, 1);
        var simulation = new SimulationState(initial, new[] { farm });

        bool upgraded = simulation.TryUpgrade(farm);

        Equal(false, upgraded);
        Equal(1, farm.Level);
        Equal(initial, simulation.Warehouse);
    }

    private static void BuildingRejectsInvalidLevel()
    {
        Throws<ArgumentOutOfRangeException>(() => new Farm("Ферма", 0));
    }

    private static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"Ожидалось: {expected}; получено: {actual}.");
        }
    }

    private static void Throws<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException($"Ожидалось исключение {typeof(TException).Name}.");
    }
}
