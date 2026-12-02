using ResManSim.Domain;
using ResManSim.Simulation;

namespace ResManSim;

internal static class Program
{
    private static void Main()
    {
        var simulation = new SimulationState(
            new ResourceBundle(wood: 20, stone: 10, food: 10),
            new Building[]
            {
                new LumberMill("Лесопилка"),
                new Mine("Шахта"),
                new Farm("Ферма")
            });

        Console.WriteLine("Симулятор управления ресурсами");
        Console.WriteLine("Развивайте здания и следите за запасами.\n");

        while (true)
        {
            ShowStatus(simulation);
            Console.WriteLine("1 — завершить день");
            Console.WriteLine("2 — улучшить здание");
            Console.WriteLine("0 — выйти");
            Console.Write("Выберите действие: ");

            string? command = Console.ReadLine();
            Console.WriteLine();

            switch (command)
            {
                case "1":
                    ResourceBundle produced = simulation.AdvanceDay();
                    Console.WriteLine($"Здания произвели: {produced}\n");
                    break;
                case "2":
                    UpgradeBuilding(simulation);
                    break;
                case "0":
                case null:
                    Console.WriteLine("Симуляция завершена.");
                    return;
                default:
                    Console.WriteLine("Неизвестная команда.\n");
                    break;
            }
        }
    }

    private static void ShowStatus(SimulationState simulation)
    {
        Console.WriteLine($"День: {simulation.ElapsedDays}");
        Console.WriteLine($"Склад: {simulation.Warehouse}");
        Console.WriteLine("Здания:");

        for (int i = 0; i < simulation.Buildings.Count; i++)
        {
            Building building = simulation.Buildings[i];
            Console.WriteLine(
                $"  {i + 1}. {building.Name}, уровень {building.Level}; " +
                $"производство: {building.Produce()}; улучшение: {building.GetUpgradeCost()}");
        }

        Console.WriteLine();
    }

    private static void UpgradeBuilding(SimulationState simulation)
    {
        Console.Write("Номер здания: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int number) || number < 1 || number > simulation.Buildings.Count)
        {
            Console.WriteLine("Здание с таким номером не найдено.\n");
            return;
        }

        Building building = simulation.Buildings[number - 1];
        ResourceBundle cost = building.GetUpgradeCost();

        if (!simulation.TryUpgrade(building))
        {
            Console.WriteLine($"Не хватает ресурсов. Требуется: {cost}\n");
            return;
        }

        Console.WriteLine($"{building.Name} улучшено до уровня {building.Level}. Списано: {cost}\n");
    }
}
