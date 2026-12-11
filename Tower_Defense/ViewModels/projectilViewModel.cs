namespace Tower_Defense.ViewModels;

/// <summary>
///     what the view needs to draw one projectile : its place on the map, in pixels
/// </summary>
public class ProjectileViewModel(double left, double top) : ViewModelBase
{
    public double Left { get; } = left;   // pixels from the left of the map
    public double Top { get; } = top;     // pixels from the top of the map
}