using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;

public class AoeTowerFactory : TowerFactory
{
    public override string Name { get; } = "AOE Tower";
    public override int Price { get; } = 100;

    public override Tower Create(Position pos)
    {
        return new AoeTower(pos, Price);
    }
}