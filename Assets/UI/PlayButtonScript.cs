using UnityEngine;

public class PlayButtonScript : MonoBehaviour
{
    public GameObject onFieldPlayers;

    public void LightTheBeacons()
    {
       Player[] playerScripts = onFieldPlayers.GetComponentsInChildren<Player>();

        // Reset event execution flags for a fresh play-through.
        var playerMenu = FindObjectOfType<PlayerMenuScript>();
        Player.ballCarrier = playerMenu != null ? playerMenu.passerOfBall : null;

        for (int i = 0; i < playerScripts.Length; i++) 
        {
            Player playerScript = (Player)playerScripts.GetValue(i);

            if (playerScript.runningLine != null && playerScript.runningLine.eventInfo != null)
                playerScript.runningLine.eventInfo.hasEventBeenMade = false;

            playerScript.GondorCallsForAid();
        }
    }
}
