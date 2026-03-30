using UnityEngine;
using UnityEngine.InputSystem;

public class CameraPanning : MonoBehaviour
{
    Vector3 cameraPosition;
    public double modulusMaxYValue;
    public double modulusMaxXValue;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null)
            return;

        cameraPosition = transform.position;

        if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.isPressed)
        {
            if (cameraPosition.x > -modulusMaxXValue)
                cameraPosition.x -= 5f;
        }

        if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.isPressed)
        {
            if (cameraPosition.y < modulusMaxYValue)
                cameraPosition.y += 5f;
        }

        if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.isPressed)
        {
            if (cameraPosition.y > -modulusMaxYValue)
                cameraPosition.y -= 5f;
        }

        if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.isPressed)
        {
            if (cameraPosition.x < modulusMaxXValue)
                cameraPosition.x += 5f;
        }

        transform.position = cameraPosition;
    }
}
