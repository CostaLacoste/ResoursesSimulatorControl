namespace ResManSim.Domain;

public interface IUpgradable
{
    int Level { get; }
    ResourceBundle GetUpgradeCost();
}
