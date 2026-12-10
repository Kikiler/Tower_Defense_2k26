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
        // Exemplaire « vitrine » : sert seulement à lire le nom et le prix.
        TowerTypes.Add(new BaseTower(new Position(0, 0)));
    }

    [RelayCommand]
    private void BuyTower(IBuyable item)
    {
        if (Gold < item.Price)
            return; // pas assez d'or : on n'achète pas

        Gold -= item.Price;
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
    
    // TEMPORAIRE : le vrai prix viendra de la définition des tours.
    

    public List<TileViewModel> Tiles { get; } = new();


    public GameViewModel()
    {
        foreach (string line in _map)
        {
            foreach (char letter in line)
            {
                if (letter == 'P')
                    Tiles.Add(new TileViewModel(Brushes.SaddleBrown));
                else
                    Tiles.Add(new TileViewModel(Brushes.Green));
            }
        }
        LoadTowerTypes();
    }
    
    
}
