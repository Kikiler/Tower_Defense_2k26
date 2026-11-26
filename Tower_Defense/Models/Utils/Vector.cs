using System;

namespace Tower_Defense.Models.Utils;

public class Vector(int x, int y)
{
    public int X
    {
        get;
        set;
    } = x;

    public int Y
    {
        get;
        set;
    } = y;
    public double Norm()
    {
        return Math.Sqrt(Math.Pow(X, 2) + Math.Pow(Y, 2));
    }

    public Vector Copy()
    {
        return new Vector(X, Y);
    }
}

    
