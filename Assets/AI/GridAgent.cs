using System.Collections.Generic;
using UnityEngine;

public abstract class GridAgent : MonoBehaviour
{
    protected MazeGrid grid;
    protected AStarPathfinder pathfinder;
    protected Transform player;
    protected List<Vector2Int> path = new List<Vector2Int>();
    protected float speed = 2.4f;
    protected float repathTimer;

    public abstract bool Initialize(MazeGrid maze, Transform playerTransform);
    public abstract void ResetAgent();

    protected void FollowPath(float deltaTime)
    {
        if (path.Count == 0)
            return;
        Vector3 target = grid.CellToWorld(path[0]);
        transform.position = Vector3.MoveTowards(transform.position, target, speed * deltaTime);
        if (Vector3.Distance(transform.position, target) < 0.04f)
        {
            transform.position = target;
            path.RemoveAt(0);
        }
    }

    protected void RecalculatePath(Vector2Int destination)
    {
        Vector2Int start = grid.ClosestWalkableCell(grid.WorldToCell(transform.position));
        path = pathfinder.FindPath(start, destination);
    }

    protected void MoveDirectlyToward(Vector2Int destination, float deltaTime)
    {
        if (!grid.IsWalkable(destination))
            return;
        Vector3 target = grid.CellToWorld(destination);
        transform.position = Vector3.MoveTowards(transform.position, target, speed * deltaTime);
    }

}
