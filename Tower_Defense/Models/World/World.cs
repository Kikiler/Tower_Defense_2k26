using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Projectiles;
using Tower_Defense.Models.Spells;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.World;

public class World(int startGold, Map map)
{
    private const double MobSpeed = 1.0;

    private const double HitRadius = 0.5;

    // speed of the projectiles, in tiles per second
    private const double ProjectileSpeed = 12.0;

    // time a tower waits between two shots, in ms
    private const int FireDelayMs = 1000;
    private readonly Dictionary<Mob, double[]> _affected = new(); // Key = Mob, Value = [slowtimer, slow factor]
    private readonly List<Entity> _ents = [];

    // mob types that can be used in waves.json -> the factory that creates them on the spawn
    private readonly Dictionary<string, MobFactory> _mobFactories = new()
    {
        ["base"] = new BaseMobFactory(map.Path[0]),
        ["tough"] = new ToughMobFactory(map.Path[0]),
        ["fast"] = new FastMobFactory(map.Path[0])
    };

    private readonly Nexus _nexus = new(map.Path[^1]);
    private readonly Dictionary<Mob, double> _progress = new();

    private readonly Dictionary<Projectile, (double X, double Y)> _projectilePos = new();

    // time left before each tower can shoot again, in ms (0 = ready)
    private readonly Dictionary<Tower, int> _reload = new();
    private readonly List<Structure> _structs = [];

    private int _groupIndex;

    // time left before the next mob spawns, in ms
    private int _spawnCountdownMs;

    private int _spawnedInGroup;

    // the next mob to spawn : wave n°_waveIndex, group n°_groupIndex, already _spawnedInGroup mobs of that group
    private int _waveIndex;

    // the waves to play (null = no waves : nothing spawns)
    private WaveConfig? _waves;


    public Map Map { get; } = map;

    public List<Entity> Entities => [.. _ents];

    public List<Structure> Structures => [.. _structs];

    public int Budget { get; set; } = startGold;

    public int CurrentWave { get; set; }

    /// <summary>damage dealt to the mobs since the beginning of the game</summary>
    public int Score { get; private set; }

    /// <summary>the spell of the player</summary>
    public Spell Spell { get; init; } = new LightningSpell();

    /// <summary>the spell is ready and there is a mob to hit : it is never wasted</summary>
    public bool CanCastSpell => Spell.IsReady && _ents.Any(ent => ent is Mob && ent.IsAlive());

    /// <summary>health left to the nexus</summary>
    public int NexusHp => Math.Max(0, _nexus.HpBar);

    /// <summary>defeat : the nexus is destroyed</summary>
    public bool IsLost => !_nexus.IsAlive();

    /// <summary>victory : every wave has spawned, no mob is left and the nexus is still alive</summary>
    public bool IsWon => !IsLost
                         && _waves is not null
                         && _waveIndex >= _waves.Waves.Count
                         && !_ents.OfType<Mob>().Any();

    /// <summary>
    ///     casts the spell of the player on every living mob
    ///     refused while it is recharging or without any mob
    /// </summary>
    public bool CastSpell()
    {
        if (!CanCastSpell) return false;

        var hpBefore = MobsHp();
        Spell.Cast(_ents.OfType<Mob>().Where(mob => mob.IsAlive()));
        Score += hpBefore - MobsHp(); // the damage of the spell counts in the score too
        return true;
    }

    /// <summary>
    ///     improves a tower
    ///     refused at the maximum level or without enough gold
    /// </summary>
    public bool Upgrade(Tower tower)
    {
        if (!tower.CanUpgrade) return false;
        if (Budget < tower.UpgradeCost) return false;

        Budget -= tower.UpgradeCost; // paid before the upgrade, because the cost grows with the level
        tower.Upgrade();
        return true;
    }

    public void Sell(Tower tower)
    {
        if (!_structs.Remove(tower)) return; // already sold

        Budget += tower.GoldValue();
        _reload.Remove(tower);
    }

    /// <summary>the tower on this tile, or null if there is none</summary>
    public Tower? TowerAt(Position pos) => _structs.OfType<Tower>().FirstOrDefault(tower => tower.Position == pos);

    public bool HasTowerAt(Position pos) => TowerAt(pos) is not null;


    /// <summary>
    ///     create a tower at [x, y] (x = column, y = row)
    ///     refused outside the map, on the route, on another tower or without enough gold
    /// </summary>
    public bool Build(TowerFactory factory, int x, int y)
    {
        if (x < 0 || y < 0) return false; // new Position(-1, ...) would throw
        var pos = new Position(x, y);

        if (!Map.IsInside(pos)) return false;
        if (Map.IsPath(x, y)) return false;
        if (HasTowerAt(pos)) return false;
        if (Budget < factory.Price) return false;

        Budget -= factory.Price;
        _structs.Add(factory.Create(pos)); // World ne sait pas QUELLE tour c'est
        return true;
    }

    public void AddMob(Mob mob)
    {
        _ents.Add(mob);
        if (mob is FastMob fm) _affected[mob] = [10, fm.SpeedingFactor];
        _progress[mob] = 0;
    }

    public (double X, double Y) MobPosition(Mob mob)
    {
        var progress = _progress[mob];
        var i = (int)progress; // last tile passed
        var t = progress - i; // how far toward the next tile, between 0 and 1

        var from = Map.Path[i];
        if (i == Map.Path.Count - 1) // on the nexus : there is no next tile
            return (from.X, from.Y);

        var to = Map.Path[i + 1];
        return (from.X + (to.X - from.X) * t,
            from.Y + (to.Y - from.Y) * t);
    }

    /// <summary>
    ///     exact position of a projectile, with decimals, for the display
    ///     X = column, Y = row
    /// </summary>
    public (double X, double Y) ProjectilePosition(Projectile projectile)
    {
        return _projectilePos[projectile];
    }

    /// <summary>
    ///     adds a projectile to the world, at the position where it is created (the tower)
    /// </summary>
    private void AddProjectile(Projectile projectile)
    {
        _ents.Add(projectile);
        _projectilePos[projectile] = (projectile.Position.X, projectile.Position.Y);
    }

    /// <summary>
    ///     true if the projectile is close enough to the mob to hit it
    /// </summary>
    private bool Touches(Projectile projectile, Mob mob)
    {
        var (px, py) = _projectilePos[projectile];
        return DistanceTo(mob, px, py) < HitRadius;
    }

    /// <summary>
    ///     distance between a mob and the point (x, y), in tiles
    /// </summary>
    private double DistanceTo(Mob mob, double x, double y)
    {
        var (mx, my) = MobPosition(mob);
        return Math.Sqrt((x - mx) * (x - mx) + (y - my) * (y - my));
    }

    /// <summary>
    ///     the mobs hurt by an impact : the one that was touched,
    ///     and the ones around it if the projectile has area damage
    /// </summary>
    private List<Mob> MobsHurt(Projectile projectile, Mob touched)
    {
        if (projectile.SplashRadius <= 0) return [touched];

        var (x, y) = MobPosition(touched);
        return _ents.OfType<Mob>()
            .Where(mob => mob.IsAlive() && DistanceTo(mob, x, y) <= projectile.SplashRadius)
            .ToList();
    }

    /// <summary>
    ///     gives the waves to play, starting with a pause before the first one
    ///     throws if a wave uses a mob type that does not exist
    /// </summary>
    public void StartWaves(WaveConfig waves)
    {
        foreach (var wave in waves.Waves)
        foreach (var group in wave.Groups)
            if (!_mobFactories.ContainsKey(group.MobType))
                throw new InvalidDataException($"unknown mob type \"{group.MobType}\" in the waves");

        _waves = waves;
        _waveIndex = 0;
        _groupIndex = 0;
        _spawnedInGroup = 0;
        _spawnCountdownMs = waves.DelayBetweenWavesMs; // time to build towers before wave 1
    }

    /// <summary>
    ///     makes the mobs of the waves appear on the spawn, one after the other
    /// </summary>
    private void SpawnMobs(int elapsedMs)
    {
        if (_waves is null) return;

        _spawnCountdownMs -= elapsedMs;

        // "while" and not "if" : with a short interval, several mobs can be due in the same tick
        while (_spawnCountdownMs <= 0 && _waveIndex < _waves.Waves.Count)
        {
            var wave = _waves.Waves[_waveIndex];
            var group = wave.Groups[_groupIndex];

            CurrentWave = _waveIndex + 1;
            AddMob(_mobFactories[group.MobType].Spawn());
            _spawnedInGroup++;

            if (_spawnedInGroup < group.Count)
            {
                // next mob of the same group
                _spawnCountdownMs += group.IntervalMs;
            }
            else if (_groupIndex + 1 < wave.Groups.Count)
            {
                // group finished : next group of the same wave
                _groupIndex++;
                _spawnedInGroup = 0;
                _spawnCountdownMs += wave.Groups[_groupIndex].IntervalMs;
            }
            else
            {
                // wave finished : next wave, after a pause
                _waveIndex++;
                _groupIndex = 0;
                _spawnedInGroup = 0;
                _spawnCountdownMs += _waves.DelayBetweenWavesMs;
            }
        }
    }

    /// <summary>
    ///     advances the world by elapsedMs milliseconds
    ///     called by the ViewModel at every tick of the timer
    /// </summary>
    public void Update(int elapsedMs)
    {
        Spell.Recharge(elapsedMs);
        SpawnMobs(elapsedMs);
        MoveMobs(elapsedMs);
        TowersShoot(elapsedMs);
        MoveProjectiles(elapsedMs);

        // health lost by the mobs = damage dealt, even if a projectile hits several mobs
        var hpBefore = MobsHp();
        ProjectilesHit();
        Score += hpBefore - MobsHp();

        NexusKillOnTouch();
        RemoveDeadEntities();
    }


    private void MoveMobs(int elapsedMs)
    {
        var last = Map.Path.Count - 1; // index of the nexus tile

        foreach (var mob in _progress.Keys.ToList())
        {
            double progress;
            if (_affected.TryGetValue(mob, out var s))
            {
                progress = _progress[mob] + s[1] * MobSpeed * elapsedMs / 1000.0;
                s[0] -= elapsedMs / 1000.0; // 1000.0 and not 1000 : 16 / 1000 = 0 with integers
                if (s[0] <= 0) _affected.Remove(mob);
            }
            else
            {
                progress = _progress[mob] + MobSpeed * elapsedMs / 1000.0;
            }

            if (progress > last) progress = last; // stops on the nexus
            _progress[mob] = progress;

            // the tile the mob is on = the last tile of the route it has passed
            if (mob is IMovable movable)
                movable.Move(Map.Path[(int)progress]);
        }
    }

    /// <summary>
    ///     every tower that has reloaded shoots at a mob in its range
    /// </summary>
    private void TowersShoot(int elapsedMs)
    {
        foreach (var tower in _structs.OfType<Tower>().ToList())
        {
            // count down the time before the next shot, without going under 0
            var reload = Math.Max(0, _reload.GetValueOrDefault(tower) - elapsedMs);
            _reload[tower] = reload;
            if (reload > 0) continue; // still reloading

            tower.TargetAmong(_ents);
            var projectile = tower.Shoot(); // null if no mob in range
            if (projectile is null) continue;

            // the mob is often between two tiles : aim at its exact position
            var (mx, my) = MobPosition(tower.Target!);
            projectile.Direction = Vector.Towards(tower.Position.X, tower.Position.Y, mx, my);

            AddProjectile(projectile);
            _reload[tower] = FireDelayMs; // must wait before shooting again
        }
    }

    /// <summary>
    ///     every projectile flies straight in its direction
    ///     a projectile that leaves the map is lost
    /// </summary>
    private void MoveProjectiles(int elapsedMs)
    {
        var step = ProjectileSpeed * elapsedMs / 1000.0; // tiles traveled during this tick

        foreach (var projectile in _projectilePos.Keys.ToList())
        {
            var (px, py) = _projectilePos[projectile];
            var x = px + projectile.Direction.X * step;
            var y = py + projectile.Direction.Y * step;

            if (x < -1 || y < -1 || x > Map.Width || y > Map.Height)
            {
                _ents.Remove(projectile);
                _projectilePos.Remove(projectile);
                continue;
            }

            _projectilePos[projectile] = (x, y);
        }
    }

    /// <summary>
    ///     total health of the mobs on the map
    /// </summary>
    private int MobsHp() => _ents.OfType<Mob>().Sum(mob => mob.HpBar);

    /// <summary>
    ///     every projectile that touches a living mob damages it, once
    /// </summary>
    private void ProjectilesHit()
    {
        foreach (var projectile in _ents.OfType<Projectile>())
        {
            if (!projectile.IsAlive()) continue; // already spent

            foreach (var mob in _ents.OfType<Mob>())
            {
                if (!mob.IsAlive()) continue; // don't waste a shot on a dead mob
                if (!Touches(projectile, mob)) continue;

                foreach (var hurt in MobsHurt(projectile, mob))
                {
                    projectile.Hit(hurt);
                    if (projectile is SlowingProjectile sp)
                        _affected[hurt] = [sp.SlowingTimerInSec, sp.slowFactor];
                }

                break; // one projectile = one impact
            }
        }
    }

    /// <summary>
    ///     removes every dead entity from the world
    ///     a killed mob gives its gold value to the budget
    /// </summary>
    private void RemoveDeadEntities()
    {
        foreach (var ent in _ents.ToList())
        {
            if (ent.IsAlive()) continue;

            _ents.Remove(ent);

            if (ent is Mob mob)
            {
                Budget += mob.GoldValue(); // reward for the kill
                _progress.Remove(mob);
                _affected.Remove(mob);
            }
            else if (ent is Projectile projectile)
            {
                _projectilePos.Remove(projectile);
            }
        }
    }

    /// <summary>
    ///     removes an entity who touched the nexus
    /// </summary>
    public void NexusKillOnTouch()
    {
        foreach (var ent in _ents.ToList())
        {
            if (ent is not Mob mob) continue;
            if (!mob.IsAlive()) continue; // already dead : RemoveDeadEntities gives its gold

            if (_nexus.IsAround(mob.Position))
            {
                _nexus.TakeDamage(mob.Attack());
                mob.TakeDamage(short.MaxValue);
                _ents.Remove(mob);
                _progress.Remove(mob);
                _affected.Remove(mob);
            }
        }
    }
}