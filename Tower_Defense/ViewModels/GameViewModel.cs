using System.Collections.Generic;
using Avalonia.Media;

namespace Tower_Defense.ViewModels;

public class GameViewModel : ViewModelBase
{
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
    }
}