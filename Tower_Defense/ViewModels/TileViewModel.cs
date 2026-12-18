using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Tower_Defense.ViewModels;

public partial class TileViewModel : ViewModelBase
{
    public IBrush Color { get; }
    public int X { get; }   // colonne
    public int Y { get; }   // ligne

    [ObservableProperty]
    public partial bool HasTower { get; set; }  

    public TileViewModel(IBrush color, int x, int y)
    {
        Color = color;
        X = x;
        Y = y;
    }
}