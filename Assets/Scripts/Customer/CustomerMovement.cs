
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CustomerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;

    [SerializeField] private float stoppingDistance = 0.01f;

    [Header("Pathfinding Settings")]
    [SerializeField] private float repathInterval = 0.4f;

    [SerializeField] private float stuckTimeout = 3f;

    [SerializeField] private float travelTimeout = 45f;

    [Header("Navigation Reference")]
    [SerializeField] private Transform navigationPoint;

    [Header("Debug Information")]
    [SerializeField] private Vector2 destination;

    [SerializeField] private bool hasDestination;

    [SerializeField] private bool pathFailed;

    [SerializeField] private bool arrived;

    [SerializeField] private int currentPathIndex;

    [SerializeField] private List<Vector2> currentPath = new();

    private Rigidbody2D rb;

    private Pathfinding pathfinding;

    private float repathTimer;

    private float stuckTimer;

    private float travelTimer;

    private Vector2 lastProgressPosition;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        pathfinding =
            FindFirstObjectByType<Pathfinding>();
    }


    public void SetDestination(Vector2 newDestination)
    {
        destination = newDestination;

        hasDestination = true;

        arrived = false;

        pathFailed = false;

        currentPath.Clear();

        currentPathIndex = 0;

        repathTimer = 0f;

        stuckTimer = 0f;

        travelTimer = 0f;

        lastProgressPosition = GetNavigationPosition();
    }


    private void FixedUpdate()
    {
        if (!hasDestination)
            return;

        if (pathfinding == null)
        {
            FailPath();
            return;
        }

        float deltaTime = Time.fixedDeltaTime;

        Vector2 navigationPosition =
            GetNavigationPosition();

        travelTimer += deltaTime;

        repathTimer -= deltaTime;


        // Prevent endless travel.

        if (travelTimer >= travelTimeout)
        {
            FailPath();
            return;
        }


        // Check actual movement progress.

        float distanceMoved = Vector2.Distance(
            navigationPosition,
            lastProgressPosition
        );

        if (distanceMoved >= 0.02f)
        {
            lastProgressPosition = navigationPosition;

            stuckTimer = 0f;
        }
        else
        {
            stuckTimer += deltaTime;
        }


        if (stuckTimer >= stuckTimeout)
        {
            FailPath();
            return;
        }


        // Check if navigation point reached destination.

        if (Vector2.Distance(
            navigationPosition,
            destination) <= stoppingDistance &&
            pathfinding.IsSegmentClear(
                navigationPosition,
                destination))
        {
            CompleteMovement();
            return;
        }


        // Calculate path if necessary.

        if (currentPath.Count == 0 ||
            currentPathIndex >= currentPath.Count)
        {
            if (repathTimer <= 0f)
            {
                CalculatePath();
            }

            return;
        }


        Vector2 nextWaypoint =
            currentPath[currentPathIndex];


        // Check whether the path is blocked.

        if (!pathfinding.IsSegmentClear(
            navigationPosition,
            nextWaypoint))
        {
            currentPath.Clear();

            currentPathIndex = 0;

            if (repathTimer <= 0f)
            {
                CalculatePath();
            }

            return;
        }


        // Move to next waypoint if reached.

        if (Vector2.Distance(
            navigationPosition,
            nextWaypoint) <= stoppingDistance)
        {
            currentPathIndex++;

            return;
        }


        // Attempt to recalculate if stuck.

        if (stuckTimer >= 0.5f &&
            repathTimer <= 0f)
        {
            CalculatePath();

            return;
        }


        // Calculate the next navigation position.

        Vector2 nextNavigationPosition =
            Vector2.MoveTowards(
                navigationPosition,
                nextWaypoint,
                moveSpeed * deltaTime
            );


        // Convert navigation position back
        // into Rigidbody2D position.

        Vector2 nextBodyPosition =
            nextNavigationPosition -
            GetNavigationOffset();


        rb.MovePosition(nextBodyPosition);
    }

    private Vector2 GetNavigationPosition()
    {
        if (navigationPoint == null)
            return rb.position;

        return rb.position + GetNavigationOffset();
    }

    private Vector2 GetNavigationOffset()
    {
        if (navigationPoint == null)
            return Vector2.zero;

        return (Vector2)(
            navigationPoint.position - transform.position
        );
    }
    private void CalculatePath()
    {
        repathTimer = repathInterval;

        currentPathIndex = 0;

        if (pathfinding.TryFindPath(
            GetNavigationPosition(),
            destination,
            out List<Vector2> newPath))
        {
            currentPath = newPath;
        }
        else
        {
            currentPath.Clear();
        }
    }

    private void CompleteMovement()
    {
        hasDestination = false;

        arrived = true;

        pathFailed = false;

        currentPath.Clear();

        currentPathIndex = 0;

        rb.linearVelocity = Vector2.zero;
    }


    private void FailPath()
    {
        hasDestination = false;

        arrived = false;

        pathFailed = true;

        currentPath.Clear();

        currentPathIndex = 0;

        rb.linearVelocity = Vector2.zero;

        Debug.LogWarning(
            $"{gameObject.name}: " +
            $"Cannot reach destination {destination}"
        );
    }


    public bool HasArrived()
    {
        return arrived;
    }


    public bool HasFailed()
    {
        return pathFailed;
    }


    public void StopMoving()
    {
        hasDestination = false;

        arrived = false;

        pathFailed = false;

        currentPath.Clear();

        currentPathIndex = 0;

        rb.linearVelocity = Vector2.zero;
    }


    private void OnDrawGizmosSelected()
    {
        if (currentPath == null ||
            currentPath.Count == 0)
        {
            return;
        }

        Gizmos.color = Color.yellow;

        Vector3 previousPosition =
            transform.position;

        for (int i = currentPathIndex;
             i < currentPath.Count;
             i++)
        {
            Vector3 point = currentPath[i];

            Gizmos.DrawLine(
                previousPosition,
                point
            );

            Gizmos.DrawSphere(point, 0.025f);

            previousPosition = point;
        }
    }
}
