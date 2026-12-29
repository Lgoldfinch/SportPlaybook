using UnityEngine;

public class RewindButtonScript : MonoBehaviour
{
    public void RewindPlayers()
    {
        var players = PlayerMenuScript.players;

        for (int i = 0; i <= players.Length - 1; i++)
        {
            players[i].StopRun();

            if (players[i].runningLine == null) continue;

            var points = players[i].runningLine.GetLine();
            if (points == null || points.Count == 0) continue;

            var beginningOfRunningLine = points[0];
            var playerMovement = players[i].playerMovement;

            players[i].transform.position = beginningOfRunningLine;
            playerMovement.currentPositionX = 0;
            playerMovement.currentPositionY = 0;
            playerMovement.currentPositionInLine = 0;

            // Allow events to trigger again on the next play.
            if (players[i].runningLine.eventInfo != null)
                players[i].runningLine.eventInfo.hasEventBeenMade = false;
        }
    }
}
