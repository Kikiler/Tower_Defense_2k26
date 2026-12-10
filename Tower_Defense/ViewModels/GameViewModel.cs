using System.Collections.Generic;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.ViewModels;

public partial class GameViewModel : ViewModelBase
{
    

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
    public List<IBuyable> TowerTypes { get; } = new();

    private void LoadTowerTypes()
    {        
        TowerTypes.Add(new BaseTower(new Position(0, 0)));
    }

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
        RefreshTowers();                                         
    }

    
    private void RefreshTowers()
    {
        foreach (TileViewModel tile in Tiles)
            tile.HasTower = HasTowerAt(tile.X, tile.Y);
    }

    // ---- TEMPORAIRE : faux World, en attendant world.Add / world.GetTower ----
    private readonly List<Position> _fakeWorldTowers = new();

    private void AddTowerToWorld(int x, int y, string towerName)
    {
        _fakeWorldTowers.Add(new Position(x, y));   // plus tard : world.Add(x, y, towerName);
    }

    private bool HasTowerAt(int x, int y)
    {
        return _fakeWorldTowers.Contains(new Position(x, y));   // plus tard : world.GetTower(...)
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
        LoadTowerTypes();
    }
    
    
}
