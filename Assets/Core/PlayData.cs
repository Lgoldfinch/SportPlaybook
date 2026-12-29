using System;
using UnityEngine;

[Serializable]
public class PlayData
{
    public int version = 1;
    public PlayerPlayData[] players;
}

[Serializable]
public class PlayerPlayData
{
    public int playerNumber;

    // Polyline vertices for this player's run path.
    public Vector2[] points;

    // Optional per-vertex event metadata.
    public bool hasEvent;
    public int eventPositionInLine;
    public int eventType;
    public bool eventHasBeenMade;
}
