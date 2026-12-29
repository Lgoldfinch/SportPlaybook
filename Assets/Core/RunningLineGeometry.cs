using System.Collections.Generic;
using UnityEngine;

public static class RunningLineGeometry
{
    public static int NearestPointIndex(IReadOnlyList<Vector2> points, Vector2 target)
    {
        var nearest = 0;
        for (int i = 1; i < points.Count; i++)
        {
            if ((points[i] - target).sqrMagnitude < (points[nearest] - target).sqrMagnitude)
                nearest = i;
        }
        return nearest;
    }
}
