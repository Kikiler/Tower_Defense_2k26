using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Projectiles;
using Tower_Defense.Models.Scores;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;
using Tower_Defense.Models.World;

// pour TimeSpan et EventArgs
// pour DispatcherTimer

namespace Tower_Defense.ViewModels;

public partial class GameViewModel : ViewModelBase
{
    // size of one tile in pixels : must match Width/Height of a tile in GameView.axaml
    private const int TileSize = 16;

    //timer
    // Appelée automatiquement toutes les 100 ms
    private readonly DispatcherTimer _timer;

    // the size of the map and the road to the nexus come from config/map.json
    private readonly World _world = new(100, MapLoader.Load(MapLoader.DefaultPath));

    private IBuyable? _selectedTower;

    // called once when the game ends
    private readonly Action<ScoreEntry> _onGameOver;

    // called when the player wants a new game
    private readonly Action _onRestart;

    public GameViewModel(Action<ScoreEntry> onGameOver, Action onRestart)
    {
        _onGameOver = onGameOver;
        _onRestart = onRestart;

        var map = _world.Map;
        for (var y = 0; y < map.Height; y++)
        for (var x = 0; x < map.Width; x++)
            Tiles.Add(new TileViewModel(TileColor(map, x, y), x, y));

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += OnTick;
        WaveNumber = _world.CurrentWave;
        NexusHp = _world.NexusHp;
        RefreshSpell();
        _timer.Start();
        _world.StartWaves(WaveLoader.Load(WaveLoader.DefaultPath));
    }

    public ObservableCollection<ProjectileViewModel> Projectiles { get; } = new();

    [ObservableProperty] public partial int Gold { get; set; } = 100;

    [ObservableProperty] public partial int WaveNumber { get; set; }

    [ObservableProperty] public partial int NexusHp { get; set; }

    // name of the spell, with the seconds left when it is recharging
    [ObservableProperty] public partial string SpellText { get; set; } = "";

    [ObservableProperty] public partial bool IsShopOpen { get; set; }

    [ObservableProperty] public partial bool IsMenuOpen { get; set; }

    // panel of the tower the player clicked on, null when it is closed
    [ObservableProperty] public partial TowerPanelViewModel? TowerPanel { get; set; }


    /// <summary>
    ///     code pour le shop
    /// </summary>
    public IReadOnlyList<TowerFactory> TowerTypes => Catalog.Towers;

    public int Columns => _world.Map.Width;

    public ObservableCollection<MobViewModel> Mobs { get; } = new();
    public List<TileViewModel> Tiles { get; } = new();

    private static IBrush TileColor(Map map, int x, int y)
    {
        var pos = new Position(x, y);
        if (pos == map.Spawn) return Brushes.Orange;               // where the mobs appear
        if (pos == map.NexusPosition) return Brushes.MediumBlue;   // the base to defend
        return map.IsPath(x, y) ? Brushes.SaddleBrown : Brushes.Green;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        UpdateWorld(16);
        Gold = _world.Budget;
        WaveNumber = _world.CurrentWave;
        NexusHp = _world.NexusHp;
        RefreshTowers();
        RefreshMobs();
        RefreshProjectiles();
        TowerPanel?.RefreshUpgrade();
        RefreshSpell();

        if (_world.IsWon) EndGame(GameResult.Won);
        else if (_world.IsLost) EndGame(GameResult.Lost);
    }

    private void EndGame(GameResult result)
    {
        _timer.Stop();   // the world is frozen
        _onGameOver(new ScoreEntry(_world.Score, result, _world.CurrentWave, DateTime.Now));
    }


    [RelayCommand]
    private void ToggleShop()
    {
        IsShopOpen = !IsShopOpen;
    }


    /// <summary>opens or closes the menu, the game is paused while it is open</summary>
    [RelayCommand]
    private void ToggleMenu()
    {
        IsMenuOpen = !IsMenuOpen;
        if (IsMenuOpen) _timer.Stop();
        else _timer.Start();
    }

    [RelayCommand]
    private void Restart()
    {
        _timer.Stop();   // otherwise this game would keep running behind the new one
        _onRestart();
    }

    [RelayCommand]
    private void StopGame()
    {
        EndGame(GameResult.Stopped);
    }


    private bool CanCastSpell => _world.CanCastSpell;

    [RelayCommand(CanExecute = nameof(CanCastSpell))]
    private void CastSpell()
    {
        _world.CastSpell();
        RefreshSpell();
    }

    private void RefreshSpell()
    {
        var spell = _world.Spell;
        SpellText = spell.IsReady ? spell.Name : $"{spell.Name} ({Math.Ceiling(spell.RemainingMs / 1000.0)} s)";
        CastSpellCommand.NotifyCanExecuteChanged();
    }


    [RelayCommand]
    private void SelectTower(IBuyable item)
    {
        _selectedTower = item; // selected item to place
        IsShopOpen = false; // close the shop to place item
    }

    [RelayCommand]
    private void PlaceTower(TileViewModel tile)
    {
        // a click on a tower opens its panel, a click elsewhere closes it
        var tower = _world.TowerAt(new Position(tile.X, tile.Y));
        TowerPanel = tower is null ? null : new TowerPanelViewModel(tower, _world, () => TowerPanel = null);
        if (tower is not null) return;

        if (_selectedTower is not TowerFactory factory) return; // nothing to build selected

        if (!_world.Build(factory, tile.X, tile.Y)) return; // refused by the world

        Gold = _world.Budget; // the world has taken the price
        _selectedTower = null;
    }


    private void RefreshTowers()
    {
        foreach (var tile in Tiles)
        {
            var tower = _world.TowerAt(new Position(tile.X, tile.Y));
            tile.HasTower = tower is not null;
            tile.TowerColor = tower?.Color;
            tile.TowerLevel = tower?.Level ?? 0;
        }
    }

    private void UpdateWorld(int elapsedMs)
    {
        _world.Update(elapsedMs);
    }

    private void RefreshMobs()
    {
        Mobs.Clear();
        foreach (var e in _world.Entities)
            if (e is Mob mob)
            {
                var (x, y) = _world.MobPosition(mob);
                var health = mob.MaxHp > 0 ? (double)mob.HpBar / mob.MaxHp : 0;
                Mobs.Add(new MobViewModel(x * TileSize, y * TileSize, mob.Color, health));
            }
    }

    private void RefreshProjectiles()
    {
        Projectiles.Clear();
        foreach (var e in _world.Entities)
            if (e is Projectile projectile)
            {
                var (x, y) = _world.ProjectilePosition(projectile);
                Projectiles.Add(new ProjectileViewModel(x * TileSize, y * TileSize));
            }
    }
}