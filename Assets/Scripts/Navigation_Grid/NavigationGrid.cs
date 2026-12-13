using UnityEngine;

public class NavigationGrid : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField]
    private Vector2 gridSize =
        new Vector2(16f, 12f);

    [SerializeField, Min(0.05f)]
    private float cellSize = 0.25f;

    [Header("Obstacle Detection")]
    [SerializeField] private LayerMask obstacleLayer;

    [SerializeField, Min(0.01f)]
    private float agentRadius = 0.18f;

    [Header("Debug")]
    [SerializeField] private bool showGrid = true;

    private NavigationNode[,] nodes;

    private int width;
    private int height;

    private Vector2 origin;

    private ContactFilter2D obstacleFilter;

    private readonly Collider2D[] overlapResults =
        new Collider2D[1];

    private readonly RaycastHit2D[] castResults =
        new RaycastHit2D[1];


    private void Awake()
    {
        obstacleFilter = new ContactFilter2D();

        obstacleFilter.SetLayerMask(obstacleLayer);

        obstacleFilter.useTriggers = false;

        CreateGrid();
    }


    private void CreateGrid()
    {
        width = Mathf.Max(
            1,
            Mathf.FloorToInt(gridSize.x / cellSize)
        );

        height = Mathf.Max(
            1,
            Mathf.FloorToInt(gridSize.y / cellSize)
        );

        Vector2 actualSize = new Vector2(
            width * cellSize,
            height * cellSize
        );

        origin = (Vector2)transform.position -
                 actualSize * 0.5f;

        nodes = new NavigationNode[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2 worldPosition =
                    origin + new Vector2(
                        (x + 0.5f) * cellSize,
                        (y + 0.5f) * cellSize
                    );

                nodes[x, y] = new NavigationNode(
                    new Vector2Int(x, y),
                    worldPosition
                );
            }
        }
    }


    public bool IsInsideGrid(Vector2Int position)
    {
        return position.x >= 0 &&
               position.x < width &&
               position.y >= 0 &&
               position.y < height;
    }


    public NavigationNode GetNode(Vector2Int position)
    {
        if (!IsInsideGrid(position))
            return null;

        return nodes[position.x, position.y];
    }


    public NavigationNode GetNodeFromWorldPosition(
        Vector2 worldPosition)
    {
        Vector2 localPosition =
            worldPosition - origin;

        Vector2Int gridPosition = new Vector2Int(
            Mathf.FloorToInt(
                localPosition.x / cellSize
            ),
            Mathf.FloorToInt(
                localPosition.y / cellSize
            )
        );

        return GetNode(gridPosition);
    }


    public bool IsPositionClear(Vector2 position)
    {
        int hits = Physics2D.OverlapCircle(
            position,
            agentRadius,
            obstacleFilter,
            overlapResults
        );

        return hits == 0;
    }


    public bool IsSegmentClear(
        Vector2 start,
        Vector2 end)
    {
        if (!IsPositionClear(start) ||
            !IsPositionClear(end))
        {
            return false;
        }

        Vector2 direction = end - start;

        float distance = direction.magnitude;

        if (distance <= 0.001f)
            return true;

        int hits = Physics2D.CircleCast(
            start,
            agentRadius,
            direction.normalized,
            obstacleFilter,
            castResults,
            distance
        );

        return hits == 0;
    }


    // ==================== DEBUG GRID ====================

    private void OnDrawGizmosSelected()
    {
        if (!showGrid || cellSize <= 0f)
            return;

        int debugWidth = Mathf.Max(
            1,
            Mathf.FloorToInt(gridSize.x / cellSize)
        );

        int debugHeight = Mathf.Max(
            1,
            Mathf.FloorToInt(gridSize.y / cellSize)
        );

        Vector2 actualSize = new Vector2(
            debugWidth * cellSize,
            debugHeight * cellSize
        );

        Vector2 debugOrigin =
            (Vector2)transform.position -
            actualSize * 0.5f;

        ContactFilter2D debugFilter =
            new ContactFilter2D();

        debugFilter.SetLayerMask(obstacleLayer);

        debugFilter.useTriggers = false;

        for (int x = 0; x < debugWidth; x++)
        {
            for (int y = 0; y < debugHeight; y++)
            {
                Vector2 position =
                    debugOrigin + new Vector2(
                        (x + 0.5f) * cellSize,
                        (y + 0.5f) * cellSize
                    );

                bool blocked =
                    Physics2D.OverlapCircle(
                        position,
                        agentRadius,
                        debugFilter,
                        overlapResults
                    ) > 0;

                Gizmos.color = blocked
                    ? new Color(1f, 0f, 0f, 0.45f)
                    : new Color(0f, 1f, 0f, 0.2f);

                Gizmos.DrawCube(
                    position,
                    Vector3.one * cellSize * 0.9f
                );
            }
        }
    }
}