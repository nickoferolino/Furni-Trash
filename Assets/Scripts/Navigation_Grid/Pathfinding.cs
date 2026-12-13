
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NavigationGrid))]
public class Pathfinding : MonoBehaviour
{
    private NavigationGrid navigationGrid;

    private readonly Vector2Int[] directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };


    private void Awake()
    {
        navigationGrid =
            GetComponent<NavigationGrid>();
    }


    public bool TryFindPath(
        Vector2 startPosition,
        Vector2 targetPosition,
        out List<Vector2> path)
    {
        path = new List<Vector2>();

        // Ensure newly moved furniture colliders
        // are reflected in physics queries.

        Physics2D.SyncTransforms();

        NavigationNode startNode =
            navigationGrid.GetNodeFromWorldPosition(
                startPosition
            );

        NavigationNode targetNode =
            navigationGrid.GetNodeFromWorldPosition(
                targetPosition
            );


        // Both positions must be inside the grid.

        if (startNode == null || targetNode == null)
            return false;


        // Both positions must have physical clearance.

        if (!navigationGrid.IsPositionClear(startPosition) ||
            !navigationGrid.IsPositionClear(targetPosition))
        {
            return false;
        }


        // Use direct movement if there are no obstacles.

        if (navigationGrid.IsSegmentClear(
            startPosition,
            targetPosition))
        {
            path.Add(targetPosition);

            return true;
        }


        // If both positions occupy the same cell
        // but direct movement is blocked, fail safely.

        if (startNode == targetNode)
            return false;


        // Nodes waiting to be explored.

        List<NavigationNode> openSet = new();

        // Nodes already explored.

        HashSet<NavigationNode> closedSet = new();

        // Distance traveled from the starting node.

        Dictionary<NavigationNode, float> gCosts = new();

        // Used to reconstruct the final path.

        Dictionary<NavigationNode, NavigationNode>
            cameFrom = new();


        openSet.Add(startNode);

        gCosts[startNode] = 0f;


        while (openSet.Count > 0)
        {
            NavigationNode currentNode =
                GetLowestCostNode(
                    openSet,
                    gCosts,
                    targetNode,
                    targetPosition
                );


            // Destination found.

            if (currentNode == targetNode)
            {
                List<Vector2> originalPath = RetracePath(
                    startNode,
                    targetNode,
                    targetPosition,
                    cameFrom
                );


                path = SmoothPath(
                    startPosition,
                    originalPath
                );

                return true;
            }


            openSet.Remove(currentNode);

            closedSet.Add(currentNode);


            Vector2 currentPosition =
                GetNodePosition(
                    currentNode,
                    startNode,
                    targetNode,
                    startPosition,
                    targetPosition
                );


            foreach (Vector2Int direction in directions)
            {
                Vector2Int neighborPosition =
                    currentNode.GridPosition + direction;

                NavigationNode neighbor =
                    navigationGrid.GetNode(
                        neighborPosition
                    );


                if (neighbor == null ||
                    closedSet.Contains(neighbor))
                {
                    continue;
                }


                Vector2 neighborWorldPosition =
                    GetNodePosition(
                        neighbor,
                        startNode,
                        targetNode,
                        startPosition,
                        targetPosition
                    );


                // Reject blocked movement segments.

                if (!navigationGrid.IsSegmentClear(
                    currentPosition,
                    neighborWorldPosition))
                {
                    continue;
                }


                float tentativeGCost =
                    gCosts[currentNode] +
                    Vector2.Distance(
                        currentPosition,
                        neighborWorldPosition
                    );


                bool hasPreviousCost =
                    gCosts.TryGetValue(
                        neighbor,
                        out float previousGCost
                    );


                if (!hasPreviousCost ||
                    tentativeGCost < previousGCost)
                {
                    gCosts[neighbor] =
                        tentativeGCost;

                    cameFrom[neighbor] =
                        currentNode;


                    if (!openSet.Contains(neighbor))
                    {
                        openSet.Add(neighbor);
                    }
                }
            }
        }


        // No valid route exists.

        return false;
    }


    private NavigationNode GetLowestCostNode(
        List<NavigationNode> openSet,
        Dictionary<NavigationNode, float> gCosts,
        NavigationNode targetNode,
        Vector2 targetPosition)
    {
        NavigationNode bestNode = openSet[0];

        float bestCost = float.PositiveInfinity;


        foreach (NavigationNode node in openSet)
        {
            Vector2 position = node == targetNode
                ? targetPosition
                : node.WorldPosition;

            float hCost = Vector2.Distance(
                position,
                targetPosition
            );

            float fCost = gCosts[node] + hCost;


            if (fCost < bestCost)
            {
                bestCost = fCost;

                bestNode = node;
            }
        }

        return bestNode;
    }

    private List<Vector2> SmoothPath(
    Vector2 startPosition,
    List<Vector2> originalPath)
    {
        List<Vector2> smoothedPath = new();

        Vector2 currentPosition = startPosition;

        int currentIndex = 0;

        while (currentIndex < originalPath.Count)
        {
            int furthestIndex = currentIndex;


            // Find the furthest waypoint
            // that we can directly reach.

            for (int i = originalPath.Count - 1;
                 i >= currentIndex;
                 i--)
            {
                if (navigationGrid.IsSegmentClear(
                    currentPosition,
                    originalPath[i]))
                {
                    furthestIndex = i;

                    break;
                }
            }


            // Keep only the necessary waypoint.

            Vector2 nextPosition =
                originalPath[furthestIndex];

            smoothedPath.Add(nextPosition);


            // Continue checking from this waypoint.

            currentPosition = nextPosition;

            currentIndex = furthestIndex + 1;
        }

        return smoothedPath;
    }


    private Vector2 GetNodePosition(
        NavigationNode node,
        NavigationNode startNode,
        NavigationNode targetNode,
        Vector2 startPosition,
        Vector2 targetPosition)
    {
        if (node == startNode)
            return startPosition;

        if (node == targetNode)
            return targetPosition;

        return node.WorldPosition;
    }


    private List<Vector2> RetracePath(
        NavigationNode startNode,
        NavigationNode targetNode,
        Vector2 targetPosition,
        Dictionary<NavigationNode, NavigationNode>
            cameFrom)
    {
        List<Vector2> path = new();

        NavigationNode currentNode = targetNode;


        while (currentNode != startNode)
        {
            Vector2 position =
                currentNode == targetNode
                    ? targetPosition
                    : currentNode.WorldPosition;

            path.Add(position);

            currentNode = cameFrom[currentNode];
        }


        path.Reverse();

        return path;
    }


    public bool IsSegmentClear(
        Vector2 start,
        Vector2 end)
    {
        return navigationGrid.IsSegmentClear(
            start,
            end
        );
    }
}
