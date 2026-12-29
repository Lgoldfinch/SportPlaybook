using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Line : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public EdgeCollider2D edgeCollider;
    public float lineSpacing;
    public GameObject player;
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

    private void Update()
    {
        // Only allow event placement while in event mode and for pass events for now.
        if (!EventModeButtonScript.isEventModeEnabled || !PointerInput.PointerDownThisFrame())
            return;

        bool isPassMode = EventTypeHandler.currentDynamicEventType == (int)EventTypeHandler.DynamicEventTypes.pass;
        if (!isPassMode || PointerInput.IsPointerOverUI())
            return;

        Vector2 clickedPosition = Camera.main.ScreenToWorldPoint(PointerInput.PointerPosition);
        if (edgeCollider.enabled && edgeCollider.OverlapPoint(clickedPosition))
            PlaceEvent(clickedPosition);
    }

    private void PlaceEvent(Vector2 clickedPosition)
    {
        var playerMenuScript = GetComponentInParent<PlayerMenuScript>();
        var lineBasedEvent = GetComponent<LineBasedEvent>();

        eventPositionInLine = RunningLineGeometry.NearestPointIndex(points, clickedPosition);
        eventInfo = lineBasedEvent.MakeEvent(playerMenuScript.passerOfBall);
        lineBasedEvent.MakeMarker(eventPositionInLine, points);
        Player.isLookingForPassRecipient = false;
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