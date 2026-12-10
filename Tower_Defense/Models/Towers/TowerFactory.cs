using System;
using System.Collections.Generic;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;

public static class TowerFactory
{
    // Crée la bonne tour à partir de son nom (utilisé par World.Add)
    public static Tower Create(string towerName, Position position)
    {
        return towerName switch
        {
            "Base" => new BaseTower(position),
            _ => throw new ArgumentException($"Tour inconnue : {towerName}")
        };
    }

    // Toutes les tours disponibles (utilisé par le shop)
    public static List<Tower> AvailableTowers()
    {
        return new List<Tower>
        {
            Create("Base", new Position(0, 0)),
        };
    }
}