using Avalonia.Media;

namespace Tower_Defense.ViewModels;

public class TileViewModel
{
    public IBrush Color { get; }

    public TileViewModel(IBrush color)
    {
        Color = color;
    }
}