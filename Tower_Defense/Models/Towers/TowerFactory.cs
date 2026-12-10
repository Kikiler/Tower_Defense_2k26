using System;
using System.Collections.Generic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;

public abstract class TowerFactory : IBuyable
{
    public abstract string Name { get; }
    public abstract int Price { get; }
    public abstract Tower Create(Position pos);
}