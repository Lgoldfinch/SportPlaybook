using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Line : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public EdgeCollider2D edgeCollider;
    public float lineSpacing;
    public GameObject player;
    public float tolerance;
    private List<Vector2> points;
    public int eventPositionInLine;
    public GameObject EventTypeButton;
    public EventInformation eventInfo; // do we need position in here? Maybe for other types of events.
    public GameObject marker;

    public void UpdateLine(Vector2 mousePosition)
    {
        if (points == null)
        {
            points = new List<Vector2>();

            AddPoint(mousePosition);
            return;
        }

        if (Vector2.Distance(points.Last(), mousePosition) > lineSpacing)
        {
            AddPoint(mousePosition);
        }
    }

    private void AddPoint(Vector2 point)
    {
        points.Add(point);

        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPosition(points.Count - 1, point);

        if (points.Count > 1)
        {
            edgeCollider.points = points.ToArray();
        }
    }

    public List<Vector2> GetLine()
    {
        return points;
    }

    public void SetLinePoints(List<Vector2> newPoints)
    {
        points = newPoints != null ? new List<Vector2>(newPoints) : null;

        if (lineRenderer == null)
            return;

        if (points == null || points.Count == 0)
        {
            lineRenderer.positionCount = 0;
            if (edgeCollider != null)
                edgeCollider.points = new Vector2[0];
            return;
        }

        lineRenderer.positionCount = points.Count;
        for (int i = 0; i < points.Count; i++)
            lineRenderer.SetPosition(i, points[i]);

        if (edgeCollider != null)
        {
            if (points.Count > 1)
                edgeCollider.points = points.ToArray();
            else
                edgeCollider.points = new Vector2[0];
        }
    }

    public void OnMouseDown()
    {
        // Only allow event placement while in event mode and for pass events for now.
        if (!EventModeButtonScript.isEventModeEnabled)
            return;

        bool isPassMode = EventTypeHandler.currentDynamicEventType == (int)EventTypeHandler.DynamicEventTypes.pass;
        if (!isPassMode)
            return;

        eventInfo = null;

        Vector2 clickedPosition = Camera.main.ScreenToWorldPoint(PointerInput.PointerPosition);

        // Try with increasing tolerance until we find a matching vertex.
        float originalTolerance = tolerance;
        for (int attempt = 0; attempt < 10; attempt++)
        {
            tolerance = originalTolerance + attempt * 0.25f;
            FindNearestPositionInLine(clickedPosition);

            if (eventInfo != null)
                break;
        }

        // Restore tolerance to the authored value.
        tolerance = originalTolerance;
    }

    private void FindNearestPositionInLine(Vector2 clickedPosition)
    {
        var playerMenuScript = GetComponentInParent<PlayerMenuScript>();
        var lineBasedEvent = GetComponent<LineBasedEvent>();

        var clickLocationX = clickedPosition.x;
        var clickLocationY = clickedPosition.y;

        var x1 = clickLocationX + tolerance;
        var x2 = clickLocationX - tolerance;

        var y1 = clickLocationY + tolerance;
        var y2 = clickLocationY - tolerance;

        for (int i = 0; i < lineRenderer.positionCount - 1; i++)
        {
            var pointsX = points[i].x;
            var pointsY = points[i].y;

            if (x2 <= pointsX && pointsX <= x1 && y2 <= pointsY && pointsY <= y1)
            {
                eventPositionInLine = i;
                eventInfo = lineBasedEvent.MakeEvent(playerMenuScript.passerOfBall);
                lineBasedEvent.MakeMarker(i, points);
                Player.isLookingForPassRecipient = false;
                break;
            }
        }
    }

    public bool ModifyLineCollider(bool isDrawAndEditMode)
    {
        if (isDrawAndEditMode)
        {
            return edgeCollider.enabled = true;
        }

        return edgeCollider.enabled = false;
    }
}