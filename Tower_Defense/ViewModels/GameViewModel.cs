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

namespace Tower_Defense.ViewModels;

public partial class GameViewModel : ViewModelBase
{
    private readonly World _world = new World(100, new Map(16, 8, [
        new Position(0, 4),
        new Position(9, 4),
        new Position(9, 7),
    ]));
    private TowerFactory? _selectedFactory;
    
    public GameViewModel()
    {
        for (int y = 0; y < _map.Length; y++)
        {
            for (int x = 0; x < _map[y].Length; x++)
            {
                if (_map[y][x] == 'P')
                    Tiles.Add(new TileViewModel(Brushes.SaddleBrown, x, y));
                else
                    Tiles.Add(new TileViewModel(Brushes.Green, x, y));
            }
        }
        
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _timer.Tick += OnTick;
        _timer.Start();
    }
    //timer
    private readonly DispatcherTimer _timer;
    // Appelée automatiquement toutes les 100 ms
    private void OnTick(object? sender, EventArgs e)
    {
        UpdateWorld(100);   // le Model avance de 100 ms
        RefreshTowers();    // l'affichage relit le Model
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
    // later : world.Update(elapsedMs);
    }


    /// <summary>
    /// code pour la map
    /// </summary>
    
    // G = herbe (Grass), P = chemin (Path)
    private readonly string[] _map =
    {
        "GGGGGGGGGGGGGGGG",
        "GGGGGGGGGGGGGGGG",
        "GGGGGGGPGGGGGGGG",
        "GGGGGGGPGGGGGGGG",
        "PPPPPPPPPPGGGGGG",
        "GGGGGGGGGPGGGGGG",
        "GGGGGGGGGPGGGGGG",
        "GGGGGGGGGPGGGGGG",
    };

    public int Columns => _map[0].Length;
    public List<TileViewModel> Tiles { get; } = new();
    
    
    
}
