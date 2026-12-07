using System;

namespace Tower_Defense.Models.Utils;

public class Vector(double x, double y)
{
    public double X
    {
        get;
        set;
    } = x;

    public double Y
    {
        get;
        set;
    } = y;
    public double Norm() => Math.Sqrt(Math.Pow(X, 2) + Math.Pow(Y, 2));

    public static Vector Towards(Position startPosition, Position targetPosition)
    {
        Vector toward = new Vector(Math.Abs(targetPosition.X - startPosition.X),
            Math.Abs(targetPosition.Y - startPosition.Y));

        toward.X = toward.X / toward.Norm();
        toward.Y = toward.Y / toward.Norm();
        return toward;
    }

    public Vector Copy()
    {
        return new Vector(X, Y);
    }
}

    
