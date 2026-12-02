namespace ResManSim.Domain;

public readonly record struct ResourceBundle
{
    public static ResourceBundle Empty { get; } = new(0, 0, 0);

    public int Wood { get; }
    public int Stone { get; }
    public int Food { get; }

    public ResourceBundle(int wood, int stone, int food)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(wood);
        ArgumentOutOfRangeException.ThrowIfNegative(stone);
        ArgumentOutOfRangeException.ThrowIfNegative(food);

        Wood = wood;
        Stone = stone;
        Food = food;
    }

    public ResourceBundle Add(ResourceBundle other)
    {
        return new ResourceBundle(
            checked(Wood + other.Wood),
            checked(Stone + other.Stone),
            checked(Food + other.Food));
    }

    public bool CanAfford(ResourceBundle cost)
    {
        return Wood >= cost.Wood && Stone >= cost.Stone && Food >= cost.Food;
    }

    public ResourceBundle Subtract(ResourceBundle cost)
    {
        if (!CanAfford(cost))
        {
            throw new InvalidOperationException("Недостаточно ресурсов для списания.");
        }

        return new ResourceBundle(
            Wood - cost.Wood,
            Stone - cost.Stone,
            Food - cost.Food);
    }

    public override string ToString()
    {
        return $"дерево: {Wood}, камень: {Stone}, еда: {Food}";
    }
}
