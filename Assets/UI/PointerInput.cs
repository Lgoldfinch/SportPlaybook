using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Pointer position and click state via the Input System (mouse + touch).
/// </summary>
public static class PointerInput
{
    static readonly List<RaycastResult> s_UiRaycastHits = new List<RaycastResult>(8);
    public static Vector2 PointerPosition
    {
        get
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                return Touchscreen.current.primaryTouch.position.ReadValue();
            if (Mouse.current != null)
                return Mouse.current.position.ReadValue();
            return Vector2.zero;
        }
    }

    public static bool PointerDownThisFrame()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            return true;
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
    }

    public static bool PointerUpThisFrame()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
            return true;
        return Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame;
    }

    public static bool PointerIsHeld()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            return true;
        return Mouse.current != null && Mouse.current.leftButton.isPressed;
    }

    /// <summary>
    /// True if a uGUI raycast hits something at the current pointer position.
    /// Uses <see cref="EventSystem.RaycastAll"/> because <see cref="EventSystem.IsPointerOverGameObject()"/>
    /// is unreliable with <see cref="UnityEngine.InputSystem.UI.InputSystemUIInputModule"/> (mouse id / timing).
    /// </summary>
    public static bool IsPointerOverUI()
    {
        var es = EventSystem.current;
        if (es == null)
            return false;

        var ped = new PointerEventData(es) { position = PointerPosition };

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            ped.pointerId = Touchscreen.current.primaryTouch.touchId.ReadValue();
        else
            ped.pointerId = PointerInputModule.kMouseLeftId;

        s_UiRaycastHits.Clear();
        es.RaycastAll(ped, s_UiRaycastHits);
        return s_UiRaycastHits.Count > 0;
    }
}
