using System.Collections.Generic;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.World;

/// <summary>
///     content of map.json : the size of the map and the corners of the route
///     first corner = where the mobs appear, last corner = the base to defend
/// </summary>
public class MapConfig
{
    public int Width { get; set; }
    public int Height { get; set; }
    public List<Position> Corners { get; set; } = [];
}
