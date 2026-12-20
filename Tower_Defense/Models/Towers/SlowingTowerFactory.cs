using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;

public class SlowingTowerFactory : TowerFactory
{
    public override int Price { get; } = 100;

    public override string Name { get; } = "Slowing Tower";

    public override Tower Create(Position pos)
    {
        return new SlowingTower(pos, Price);
    }
}