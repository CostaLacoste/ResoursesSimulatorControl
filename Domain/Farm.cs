namespace ResManSim.Domain;

public sealed class Farm : Building
{
    public Farm(string name, int initialLevel = 1) : base(name, initialLevel)
    {
    }

    public override ResourceBundle Produce()
    {
        return new ResourceBundle(wood: 0, stone: 0, food: checked(Level * 5));
    }

    public override ResourceBundle GetUpgradeCost()
    {
        return new ResourceBundle(
            wood: checked(Level * 5),
            stone: checked(Level * 3),
            food: 0);
    }
}
