namespace ResManSim.Domain;

public abstract class Building : IUpgradable
{
    public string Name { get; }
    public int Level { get; private set; }

    protected Building(string name, int initialLevel = 1)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название здания не может быть пустым.", nameof(name));
        }

        if (initialLevel < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(initialLevel), "Уровень должен быть не ниже 1.");
        }

        Name = name;
        Level = initialLevel;
    }

    public abstract ResourceBundle Produce();
    public abstract ResourceBundle GetUpgradeCost();

    internal void ApplyUpgrade()
    {
        Level = checked(Level + 1);
    }
}
