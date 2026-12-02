namespace ResManSim.Domain;

public sealed class LumberMill : Building
{
    public LumberMill(string name, int initialLevel = 1) : base(name, initialLevel)
    {
    }

    public override ResourceBundle Produce()
    {
        return new ResourceBundle(wood: checked(Level * 3), stone: 0, food: 0);
    }

    public override ResourceBundle GetUpgradeCost()
    {
        return new ResourceBundle(
            wood: 0,
            stone: checked(Level * 2),
            food: checked(Level * 2));
    }
}
