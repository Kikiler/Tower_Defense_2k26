using System;

namespace Tower_Defense.ViewModels;

/// <summary>
///     what the view needs to draw one mob : its place on the map, in pixels, its color and its health
/// </summary>
public class MobViewModel(double left, double top, string color, double health) : ViewModelBase
{
    // width of the health bar of a mob with all its health, in pixels : must match GameView.axaml
    public const double BarWidth = 12;

    public double Left { get; } = left;   // pixels from the left of the map
    public double Top { get; } = top;     // pixels from the top of the map
    public string Color { get; } = color;

    /// <summary>part of the health left, between 0 (dead) and 1 (all its health)</summary>
    public double Health { get; } = Math.Clamp(health, 0, 1);

    /// <summary>width of the colored part of the health bar, in pixels</summary>
    public double HealthWidth => BarWidth * Health;

    /// <summary>green, then orange, then red when the mob is almost dead</summary>
    public string HealthColor => Health > 0.5 ? "LimeGreen" : Health > 0.25 ? "Orange" : "Red";
}
