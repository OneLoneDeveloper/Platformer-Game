using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(PolygonCollider2D))]
public class CameraBoundsGizmo : MonoBehaviour
{
    [SerializeField] private Color gizmoColor = Color.green;

    private void OnDrawGizmos()
    {
        PolygonCollider2D polygon = GetComponent<PolygonCollider2D>();

        if (polygon == null) return;

        Gizmos.color = gizmoColor;

        for (int pathIndex = 0; pathIndex < polygon.pathCount; pathIndex++)
        {
            Vector2[] points = polygon.GetPath(pathIndex);

            for (int i = 0; i < points.Length; i++)
            {
                Vector3 currentPoint = transform.TransformPoint(points[i]);
                Vector3 nextPoint = transform.TransformPoint(points[(i + 1) % points.Length]);

                Gizmos.DrawLine(currentPoint, nextPoint);
            }
        }
    }
}