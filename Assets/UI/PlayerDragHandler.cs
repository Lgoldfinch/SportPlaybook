using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerDragHandler : MonoBehaviour
{
    private float startPosX;
    private float startPosY;
    private bool isBeingHeld;
    public GameObject playerSpeedSlider;
    private PlayerSpeedController playerSpeedController;
    private PlayerMovement playerMovementScript;

    private void Awake()
    {
        // This script appears to be an unfinished legacy drag implementation.
        // Prefer `MoveWithMouse` (component on the player) to avoid fighting input.
        if (GetComponent<MoveWithMouse>() != null || GetComponentInChildren<MoveWithMouse>() != null)
        {
            enabled = false;
            return;
        }

        //playerMovementScript = gameObject.GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (isBeingHeld == true)
        {
            Vector2 mousePos;
            mousePos = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
            mousePos = Camera.main.WorldToScreenPoint(mousePos);

            gameObject.transform.localPosition = new Vector3(mousePos.x - startPosX, mousePos.y - startPosY);
        }
    }

    private void OnMouseDown()
    {
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            Vector2 mousePos;
            mousePos = Mouse.current.position.ReadValue();
            mousePos = Camera.main.ViewportToWorldPoint(mousePos);

            startPosX = mousePos.x - transform.localPosition.x;
            startPosY = mousePos.y - transform.localPosition.y;

            isBeingHeld = true;

            //AttachSpeedSliderToClickedPlayer();
        }
    }

    //private void AttachSpeedSliderToClickedPlayer()
    //{
    //    playerSpeedController = playerSpeedSlider.GetComponent<PlayerSpeedController>();
    //    playerSpeedController.SetInitialMovementSpeed(playerMovementScript.moveSpeed, playerMovementScript);
    //}

    private void OnMouseUp()
    {
        isBeingHeld = false;
    }

    //public void OnEndDrag(PointerEventData eventData)
    //{
    //    transform.localPosition = Vector2.zero;
    //}

    // transform.localPosition = Vector2.zero; This will be useful for BinBehaviour. 
}
