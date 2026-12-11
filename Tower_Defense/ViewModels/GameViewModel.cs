using System.Collections.Generic;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;
using System;              // pour TimeSpan et EventArgs
using Avalonia.Threading;  // pour DispatcherTimer
using Tower_Defense.Models.World;
using Tower_Defense.Models.Mobs;
using System.Collections.ObjectModel;

namespace Tower_Defense.ViewModels;

public partial class GameViewModel : ViewModelBase
{
    //road to the nexus
    private readonly World _world = new World(100, new Map(16, 8, [
        new Position(8, 7),
        new Position(8, 5),
        new Position(4, 5),
        new Position(4, 3),
        new Position(9, 3),
        new Position(9, 0),
       
    ]));
    private TowerFactory? _selectedFactory;
    
    public GameViewModel()
    {
        var map = _world.Map;
        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                if (map.IsPath(x, y))
                    Tiles.Add(new TileViewModel(Brushes.SaddleBrown, x, y));
                else
                    Tiles.Add(new TileViewModel(Brushes.Green, x, y));
            }
        }
        
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _timer.Tick += OnTick;
        _timer.Start();
        _world.AddMob(new BaseMob(_world.Map.Path[0]));
    }
    //timer
    private readonly DispatcherTimer _timer;
    // Appelée automatiquement toutes les 100 ms
    private void OnTick(object? sender, EventArgs e)
    {
        UpdateWorld(100);   // le Model avance de 100 ms
        RefreshTowers();  
        RefreshMobs(); 
    }


    [ObservableProperty] 
    public partial int Gold { get; set; } = 100;

    [ObservableProperty] 
    public partial bool IsShopOpen { get; set; }

    [RelayCommand] 
    private void ToggleShop()
    {
        IsShopOpen = !IsShopOpen;
    }

    

    /// <summary>
    /// code pour le shop
    /// </summary>
    public List<TowerFactory> TowerTypes { get; } = new()
    {
        new BaseTowerFactory(),      
    };

    

    private IBuyable? _selectedTower;

    [RelayCommand]
    private void SelectTower(IBuyable item)
    {
        _selectedTower = item;   // selected item to place
        IsShopOpen = false;      // close the shop to place item
    }

    [RelayCommand]
    private void PlaceTower(TileViewModel tile)
    {
        if (_selectedTower is null) return;        
        if (HasTowerAt(tile.X, tile.Y)) return;    
        if (Gold < _selectedTower.Price) return;  

        Gold -= _selectedTower.Price;                        
        AddTowerToWorld(tile.X, tile.Y, _selectedTower.Name);    
        _selectedTower = null;                                  
                                                 
    }

    
    private void RefreshTowers()
    {
        foreach (TileViewModel tile in Tiles)
            tile.HasTower = HasTowerAt(tile.X, tile.Y);
    }

    /// <summary>
    /// fake world (waiting faut the real world in folder World/)
    /// </summary>
    private readonly List<Position> _fakeWorldTowers = new();

    private void AddTowerToWorld(int x, int y, string towerName)
    {
        _fakeWorldTowers.Add(new Position(x, y));   // later : world.Add(x, y, towerName);
    }

    private bool HasTowerAt(int x, int y)
    {
        return _fakeWorldTowers.Contains(new Position(x, y));   // later : world.GetTower(...)
    }
    private void UpdateWorld(int elapsedMs)
    {
        _world.Update(elapsedMs);
        
    }


    /// <summary>
    /// code pour la map
    /// </summary>
    
    // G = herbe (Grass), P = chemin (Path)
    

    public int Columns => _world.Map.Width;
    // size of one tile in pixels : must match Width/Height of a tile in GameView.axaml
    private const int TileSize = 16;

    public ObservableCollection<MobViewModel> Mobs { get; } = new();

    private void RefreshMobs()
    {
        Mobs.Clear();
        foreach (var e in _world.Entities)
        {
            if (e is Mob mob)
            {
                var (x, y) = _world.MobPosition(mob);
                Mobs.Add(new MobViewModel(x * TileSize, y * TileSize));
            }
        }
    }
    public List<TileViewModel> Tiles { get; } = new();
    
    
    
}
