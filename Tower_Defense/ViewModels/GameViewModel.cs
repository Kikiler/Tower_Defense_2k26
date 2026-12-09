using System.Collections.Generic;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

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

    [RelayCommand]
    private void BuyTower(string towerType)
    {
        int price = GetTowerPrice(towerType);

        if (Gold < price)
            return; // pas assez d'or : on n'achète pas

        Gold -= price;
    }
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
    public List<string> TowerTypes { get; } = new();
    // TEMPORAIRE : la vraie liste viendra des classes de tours (BaseTower, ...).
    // Quand elle sera prête, on changera seulement cette méthode.
    private void LoadTowerTypes()
    {
        TowerTypes.Add("Option 1");
        TowerTypes.Add("Option 2");
        TowerTypes.Add("Option 3");
    }
    // TEMPORAIRE : le vrai prix viendra de la définition des tours.
    private int GetTowerPrice(string towerType)
{
    return 50;
}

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
