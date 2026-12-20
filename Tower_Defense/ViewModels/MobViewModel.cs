namespace Tower_Defense.ViewModels;

/// <summary>
///     what the view needs to draw one mob : its place on the map, in pixels, and its color
/// </summary>
public class MobViewModel(double left, double top, string color) : ViewModelBase
{
    public double Left { get; } = left;   // pixels from the left of the map
    public double Top { get; } = top;     // pixels from the top of the map
    public string Color { get; } = color;
}