using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;

public class BaseTowerFactory : TowerFactory           
{
    public override string Name => "Base";
    public override int Price => 30;
    public override Tower Create(Position pos) => new BaseTower(pos, Price);
}