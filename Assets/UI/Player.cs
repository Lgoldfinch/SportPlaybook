using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private LineCreator lineCreatorScript;
    public  Line runningLine;
    public  GameObject playButton;
    public  PlayerMovement playerMovement;
    public  int playerNumber;
    public  static bool isLookingForPassRecipient;
    // Minimal gameplay state for pass events.
    public static Player ballCarrier;

    public bool isLineBeingDrawn;

    public GameObject drawAndEditBtn;
    DrawAndEdit drawAndEditScript;

    BoxCollider2D collider2d;

    private void Start()
    {
        lineCreatorScript = GetComponent<LineCreator>();
        playerMovement = GetComponent<PlayerMovement>();
        drawAndEditScript = drawAndEditBtn.GetComponent<DrawAndEdit>();

        collider2d = GetComponent<BoxCollider2D>();
}

 void Update()
    {
        if (isLineBeingDrawn && PointerInput.PointerUpThisFrame())
        {
            if (lineCreatorScript != null)
                lineCreatorScript.activeLine = null;
            isLineBeingDrawn = false;
            return;
        }

        if (drawAndEditScript == null || lineCreatorScript == null)
            return;

        if (!drawAndEditScript.isDrawAndEditMode || EventModeButtonScript.isEventModeEnabled)
            return;

        if (!isLineBeingDrawn && PointerInput.PointerDownThisFrame() && IsPointerOverThisPlayer())
        {
            isLineBeingDrawn = true;
            lineCreatorScript.MakeLine();
        }
    }

    public void StopRun()
    {
        StopAllCoroutines();
    }

    public void GondorCallsForAid()
    {
        StopRun();

        if (lineCreatorScript.lineExists)
        {
            playerMovement.currentPositionInLine = 0;
            StartCoroutine(playerMovement.MusterTheRohirrim(runningLine.GetLine()));
        }
    }

    public void OnMouseDown()
    {
        // Touch handling is done in Update; OnMouseDown will still fire when Unity emulates mouse.
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            return;

        if (drawAndEditScript != null && drawAndEditScript.isDrawAndEditMode && !EventModeButtonScript.isEventModeEnabled)
        {
            isLineBeingDrawn = true;
            lineCreatorScript.MakeLine();
        }
    }

    public bool ModifyPlayerCollider(bool isDrawAndEditMode) //TODO reduce duplication between this and the collider deactivator in Line. 
    {
        if (runningLine == null) // cover possbility that the line hasn't been drawn yet.
        {
            if (isDrawAndEditMode)
            {
                return collider2d.enabled = true; // TODO this can be simplified.
            }
            return collider2d.enabled = true;
        }

        else { 
            if (isDrawAndEditMode)
            {
                runningLine.ModifyLineCollider(isDrawAndEditMode);
                return collider2d.enabled = false;
            }

            runningLine.ModifyLineCollider(isDrawAndEditMode);
            return collider2d.enabled = true;
        }
    }

    private bool IsPointerOverThisPlayer()
    {
        if (PointerInput.IsPointerOverUI())
            return false;

        if (collider2d == null || !collider2d.enabled)
            return false;

        Vector2 worldPos = Camera.main.ScreenToWorldPoint(PointerInput.PointerPosition);
        return collider2d.OverlapPoint(worldPos);
    }
}

    