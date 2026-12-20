using System;

namespace Tower_Defense.Models.Utils;

public class Vector(double x, double y)
{
    public double X { get; set; } = x;

    public double Y { get; set; } = y;

    public double Norm()
    {
        return Math.Sqrt(Math.Pow(X, 2) + Math.Pow(Y, 2));
    }

    public static Vector Towards(Position startPosition, Position targetPosition)
    {
        return Towards(startPosition.X, startPosition.Y, targetPosition.X, targetPosition.Y);
    }

    public static Vector Towards(double startX, double startY, double targetX, double targetY)
    {
        var toward = new Vector(targetX - startX, targetY - startY);

        var norm = toward.Norm(); // computed once : it changes as soon as X changes
        if (norm == 0) return toward; // same position : no direction

        toward.X /= norm;
        toward.Y /= norm;
        return toward;
    }

    public Vector Copy()
    {
        return new Vector(X, Y);
    }
}