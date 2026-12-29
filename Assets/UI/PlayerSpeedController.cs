using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PlayerSpeedController : MonoBehaviour, IPointerUpHandler
{
    private Slider slider;

    private void Start()
    {
        slider = gameObject.GetComponent<Slider>();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        foreach (var player in PlayerMenuScript.players)
            player.playerMovement.moveSpeed = slider.value;
    }
}
