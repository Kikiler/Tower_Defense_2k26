using System;
using System.ComponentModel.Design;
using Avalonia;

namespace Tower_Defense.Models.Utils;

/*
 * point of a grid
 */
public class Position
{
    public int X
    {
        get;
        set
        {
            if (value < 0)
                throw new Exception($"negative values not accepted for positions");
            field = value;
        }
    }

    public int Y
    {
        get;
        set
        {
            if (value < 0)
                throw new Exception($"negative values not accepted for positions");
            field = value;
        }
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

    public override bool Equals(object? obj)
    {
        if (obj is Position pos)
            return pos.X == X && pos.Y == Y;
        return false;
    }
}