using System;

namespace Tower_Defense.Models.Utils;

public class Vector
{
    public double X
    {
        get;
        set;
    }

    public double Y
    {
        get;
        set;
    }
    public Vector(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double Norm()
    {
        return Math.Sqrt(Math.Pow(X, 2) + Math.Pow(Y, 2));
    }

    public Vector Copy()
    {
        return new Vector(X, Y);
    }
}