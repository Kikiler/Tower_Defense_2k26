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

    // color of the triangle, null when there is no tower
    [ObservableProperty]
    public partial string? TowerColor { get; set; }

    // level of the tower on this tile, 0 when there is no tower
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasGoldenTip), nameof(HasBlackBase))]
    public partial int TowerLevel { get; set; }

    /// <summary>from level 2, the tip of the triangle is golden</summary>
    public bool HasGoldenTip => TowerLevel >= 2;

    /// <summary>at level 3, the base of the triangle is black too</summary>
    public bool HasBlackBase => TowerLevel >= 3;

    public TileViewModel(IBrush color, int x, int y)
    {
        Color = color;
        X = x;
        Y = y;
    }
}