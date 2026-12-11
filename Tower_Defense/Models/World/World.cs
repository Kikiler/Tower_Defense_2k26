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
    private readonly Dictionary<Mob, double> _progress = new();
    private const double MobSpeed = 2.0;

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
    public void AddMob(Mob mob)
    {
        _ents.Add(mob);
        _progress[mob] = 0;
    }
    public (double X, double Y) MobPosition(Mob mob)
    {
        var progress = _progress[mob];
        var i = (int)progress;          // last tile passed
        var t = progress - i;           // how far toward the next tile, between 0 and 1

        var from = Map.Path[i];
        if (i == Map.Path.Count - 1)    // on the nexus : there is no next tile
            return (from.X, from.Y);

        var to = Map.Path[i + 1];
        return (from.X + (to.X - from.X) * t,
                from.Y + (to.Y - from.Y) * t);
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

    private void MoveMobs(int elapsedMs)
    {
        var last = Map.Path.Count - 1;   // index of the nexus tile

        foreach (var mob in _progress.Keys.ToList())
        {
            var progress = _progress[mob] + MobSpeed * elapsedMs / 1000.0;
            if (progress > last) progress = last;   // stops on the nexus
            _progress[mob] = progress;

            // the tile the mob is on = the last tile of the route it has passed
            if (mob is IMovable movable)
                movable.Move(Map.Path[(int)progress]);
        }
    }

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