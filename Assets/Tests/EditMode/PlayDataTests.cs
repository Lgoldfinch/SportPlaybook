using NUnit.Framework;
using UnityEngine;

public class PlayDataTests
{
    [Test]
    public void PointsAndEventFieldsSurviveJsonRoundTrip()
    {
        var points = new[] { new Vector2(1.5f, -2f), new Vector2(3f, 4.25f) };
        var original = new PlayData
        {
            players = new[]
            {
                new PlayerPlayData
                {
                    playerNumber = 10,
                    points = points,
                    hasEvent = true,
                    eventPositionInLine = 1,
                    eventType = 2,
                    eventHasBeenMade = true
                }
            }
        };

        var loaded = JsonUtility.FromJson<PlayData>(JsonUtility.ToJson(original));

        Assert.That(loaded.version, Is.EqualTo(1));
        Assert.That(loaded.players, Has.Length.EqualTo(1));
        var player = loaded.players[0];
        Assert.That(player.playerNumber, Is.EqualTo(10));
        Assert.That(player.points, Is.EqualTo(points));
        Assert.That(player.hasEvent, Is.True);
        Assert.That(player.eventPositionInLine, Is.EqualTo(1));
        Assert.That(player.eventType, Is.EqualTo(2));
        Assert.That(player.eventHasBeenMade, Is.True);
    }
}
