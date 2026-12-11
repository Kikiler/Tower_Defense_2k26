using System.Collections.Generic;
using System.Linq;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.World;

public class World(int startGold, Map map)
{
    private readonly int timeInSecBeforeNextWave = 30;
    private readonly List<Entity> _ents = [];

    public Map Map { get; } = map;
    private readonly Nexus _nexus = new(map.Path[^1]);
    public SpawnPoint SpawnPoint { get; } = new RegularSpawnPoint(map.Path[0]);

    public List<Entity> Entities => [.. _ents];

    public int Budget { get; set; } = startGold;

    public int CurrentWave { get; set; } = 0;

    public void Sell(Tower tower)
    {
        Budget += tower.GoldValue();
        _ents.Remove(tower);
    }
    
    public bool HasTowerAt(Position pos) => _ents.Any(e => e is Tower && e.Position == pos);


    /// <summary>
    ///     create a tower at [x, y] (x = column, y = row)
    ///     refused outside the map, on the route, on another tower or without enough gold
    /// </summary>
    public bool Build(TowerFactory factory, int x, int y)
    {
        if (x < 0 || y < 0) return false;   // new Position(-1, ...) would throw
        var pos = new Position(x, y);

        if (!Map.IsInside(pos)) return false;
        if (Map.IsPath(x, y)) return false;
        if (HasTowerAt(pos)) return false;
        if (Budget < factory.Price) return false;

        Budget -= factory.Price;
        _ents.Add(factory.Create(pos));   // World ne sait pas QUELLE tour c'est
        return true;
    }

    public void CreateSpawnPoint()
    {
    }

    /// <summary>
    ///     advances the world by elapsedMs milliseconds
    ///     called by the ViewModel at every tick of the timer
    /// </summary>
    public void Update(int elapsedMs)
    {
        SpawnMobs(elapsedMs);
        MoveMobs(elapsedMs);
        TowersShoot();
        MoveProjectiles(elapsedMs);
        NexusKillOnTouch();
        RemoveDeadEntities();
    }

    private void SpawnMobs(int elapsedMs) { }

    private void MoveMobs(int elapsedMs) { }

    private void TowersShoot() { }

    private void MoveProjectiles(int elapsedMs) { }

    private void RemoveDeadEntities() { }

    /// <summary>
    ///     removes an entity who touched the nexus
    ///     this method CHANGES ENTITIES so be careful to NOT give a copy of the list of entities in the world
    ///     this method expects to get the real list containing all the entities of the world
    /// </summary>
    public void NexusKillOnTouch()
    {
        foreach (var ent in _ents.ToList())
        {
            if (ent is not Mob) continue;
            if (_nexus.IsAround(ent.Position)) _ents.Remove(ent);
        }
    }
}