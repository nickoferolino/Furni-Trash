using UnityEngine;

public class NavigationNode
{
    public Vector2Int GridPosition { get; }

    public Vector2 WorldPosition { get; }

    public NavigationNode(
        Vector2Int gridPosition,
        Vector2 worldPosition)
    {
        GridPosition = gridPosition;
        WorldPosition = worldPosition;
    }
}