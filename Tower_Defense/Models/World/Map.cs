using System;
using System.Collections.Generic;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.World;

/// <summary>
///     size of the map + the route the mobs follow
///     X = column, Y = row
/// </summary>
public class Map
{
    private readonly List<Position> _path = [];

    public int Width { get; }
    public int Height { get; }

    /// <summary>every tile of the route, in order : Path[0] = spawn, Path[^1] = nexus</summary>
    public IReadOnlyList<Position> Path => _path;

    /// <summary>where the mobs appear</summary>
    public Position Spawn => _path[0];

    /// <summary>the base to defend</summary>
    public Position NexusPosition => _path[^1];

    /// <summary>
    ///     builds the route by linking the corners tile by tile
    ///     two following corners must be on the same row or on the same column
    /// </summary>
    public Map(int width, int height, List<Position> corners)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException($"map size must be positive [width, height] = [{width}, {height}]");
        if (corners.Count < 2)
            throw new ArgumentException("a route needs at least 2 corners (spawn and nexus)");

        Width = width;
        Height = height;

        foreach (var corner in corners)
            if (!IsInside(corner))
                throw new ArgumentException($"corner [{corner.X}, {corner.Y}] is outside the map");

        _path.Add(corners[0]);

        for (var i = 1; i < corners.Count; i++)
        {
            var from = corners[i - 1];
            var to = corners[i];

            if (from.X != to.X && from.Y != to.Y)
                throw new ArgumentException(
                    $"corners [{from.X}, {from.Y}] and [{to.X}, {to.Y}] are not on the same row or column");

            // -1, 0 or +1 : the direction to go from "from" to "to"
            var stepX = Math.Sign(to.X - from.X);
            var stepY = Math.Sign(to.Y - from.Y);

            var x = from.X;
            var y = from.Y;
            while (x != to.X || y != to.Y)
            {
                x += stepX;
                y += stepY;
                _path.Add(new Position(x, y));
            }
        }
    }

    public bool IsInside(Position pos) => pos.X < Width && pos.Y < Height;

    public bool IsPath(int x, int y)
    {
        if (x < 0 || y < 0) return false;   // new Position(-1, ...) would throw
        return _path.Contains(new Position(x, y));
    }
}