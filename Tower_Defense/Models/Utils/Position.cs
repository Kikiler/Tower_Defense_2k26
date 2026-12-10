using System;
namespace Tower_Defense.Models.Utils;

/*
 * point of a grid
 */
public record Position
{
    public int X
    {
        get;
    }

    public int Y
    {
        get;
    }

    public Position(int x, int y)
    {
        if (x < 0 || y < 0)
            throw new Exception($"negative values not accepted for positions [x, y] = [{x}, {y}]");
        X = x;
        Y = y;
    }

    public double Distance(Position otherPos)
    {
        return Math.Sqrt(Math.Pow(X - otherPos.X, 2) + Math.Pow(Y - otherPos.Y, 2));
    }

    public Position Copy()
    {
        return new Position(X, Y);
    }
}