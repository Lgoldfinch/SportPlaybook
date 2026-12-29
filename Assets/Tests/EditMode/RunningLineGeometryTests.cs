using NUnit.Framework;
using UnityEngine;

public class RunningLineGeometryTests
{
    private static readonly Vector2[] Points = { new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 2) };

    [TestCase(0.1f, -1f, 0)]
    [TestCase(0.3f, 1.1f, 1)]
    [TestCase(0f, 5f, 2)]
    public void NearestPointIndexPicksClosestVertex(float x, float y, int expected)
    {
        Assert.That(RunningLineGeometry.NearestPointIndex(Points, new Vector2(x, y)), Is.EqualTo(expected));
    }
}
