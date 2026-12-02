using System.Collections.ObjectModel;
using ResManSim.Domain;

namespace ResManSim.Simulation;

public sealed class SimulationState
{
    private readonly ReadOnlyCollection<Building> buildings;

    public int ElapsedDays { get; private set; }
    public ResourceBundle Warehouse { get; private set; }
    public IReadOnlyList<Building> Buildings => buildings;

    public SimulationState(ResourceBundle initialResources, IEnumerable<Building> buildings)
    {
        ArgumentNullException.ThrowIfNull(buildings);

        List<Building> buildingList = buildings.ToList();
        if (buildingList.Any(building => building is null))
        {
            throw new ArgumentException("Список зданий не может содержать null.", nameof(buildings));
        }

        Warehouse = initialResources;
        this.buildings = buildingList.AsReadOnly();
    }

    public ResourceBundle AdvanceDay()
    {
        ResourceBundle produced = ResourceBundle.Empty;

        foreach (Building building in buildings)
        {
            produced = produced.Add(building.Produce());
        }

        Warehouse = Warehouse.Add(produced);
        ElapsedDays = checked(ElapsedDays + 1);
        return produced;
    }

    public bool TryUpgrade(Building building)
    {
        ArgumentNullException.ThrowIfNull(building);

        if (!buildings.Contains(building))
        {
            throw new ArgumentException("Здание не принадлежит этой симуляции.", nameof(building));
        }

        ResourceBundle cost = building.GetUpgradeCost();
        if (!Warehouse.CanAfford(cost))
        {
            return false;
        }

        building.ApplyUpgrade();
        Warehouse = Warehouse.Subtract(cost);
        return true;
    }
}
