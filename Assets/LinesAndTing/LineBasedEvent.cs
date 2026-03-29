using UnityEngine;
using System.Collections.Generic;

public class LineBasedEvent : MonoBehaviour
{
    public GameObject marker;

    private Line owningLine;

    private void Awake()
    {
        owningLine = GetComponentInParent<Line>();
    }

    public void DoEvent(EventInformation eventInfo) // DynamicEventTypes eventType)
    {
        if (eventInfo == null)
            return;

        // Prevent double-execution even if multiple coroutines hit the same vertex.
        if (eventInfo.hasEventBeenMade)
            return;

        switch (eventInfo.eventType)
        {
            case EventTypeHandler.DynamicEventTypes.pass:
                PassBallToNextPlayer(eventInfo.playerWithBall);
                break;

            case EventTypeHandler.DynamicEventTypes.kick:
                Debug.Log($"Kick event from player {eventInfo.playerWithBall?.playerNumber ?? -1} (not implemented).");
                break;

            case EventTypeHandler.DynamicEventTypes.stopMovement:
                Debug.Log($"StopMovement event from player {eventInfo.playerWithBall?.playerNumber ?? -1} (not implemented).");
                break;

            default:
                throw new System.Exception("Argument out of DynamicEventType range");
        }

        eventInfo.hasEventBeenMade = true;
    }

    private void PassBallToNextPlayer(Player playerWithBall)
    { 
        if (playerWithBall == null)
            return;

        if (owningLine == null)
            owningLine = GetComponentInParent<Line>();

        if (owningLine == null)
            return;

        var points = owningLine.GetLine();
        if (points == null || points.Count == 0)
            return;

        int idx = Mathf.Clamp(owningLine.eventPositionInLine, 0, points.Count - 1);
        Vector2 passPoint = points[idx];

        Player recipient = FindClosestPlayerToPoint(passPoint, playerWithBall);
        Player.ballCarrier = recipient;

        Debug.Log(
            $"pass from player {playerWithBall.playerNumber} to {(recipient != null ? recipient.playerNumber.ToString() : "none")} at {passPoint}."
        );

    }

    private Player FindClosestPlayerToPoint(Vector2 point, Player exclude)
    {
        if (PlayerMenuScript.players == null)
            return null;

        float bestDistSqr = float.PositiveInfinity;
        Player best = null;

        for (int i = 0; i < PlayerMenuScript.players.Length; i++)
        {
            var candidate = PlayerMenuScript.players[i];
            if (candidate == null)
                continue;

            if (exclude != null && candidate == exclude)
                continue;

            // If a player hasn't drawn a line, it's probably not part of the active play.
            if (candidate.runningLine == null)
                continue;

            float distSqr = ((Vector2)candidate.transform.position - point).sqrMagnitude;
            if (distSqr < bestDistSqr)
            {
                bestDistSqr = distSqr;
                best = candidate;
            }
        }

        return best;
    }


    public void MakeMarker(int positionForMarker, List<Vector2> points)
    {
        GameObject makeYourMarker = Instantiate(marker);
        makeYourMarker.transform.position = points[positionForMarker];
    }

    public EventInformation MakeEvent(Player passerOfBall)
    {

        switch (EventTypeHandler.currentDynamicEventType)
        {
            case 0:
                return new EventInformation(passerOfBall, EventTypeHandler.DynamicEventTypes.pass, false);
            case 1:
                return new EventInformation(passerOfBall, EventTypeHandler.DynamicEventTypes.kick, false);
            case 2:
                return new EventInformation(passerOfBall, EventTypeHandler.DynamicEventTypes.stopMovement, false);
            default: throw new System.Exception("Argument out of DynamicEventType range");
        }
    }
}