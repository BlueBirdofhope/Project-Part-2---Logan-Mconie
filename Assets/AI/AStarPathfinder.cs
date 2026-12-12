using System.Collections.Generic;
using UnityEngine;

public sealed class AStarPathfinder
{
    private readonly MazeGrid grid;

    public AStarPathfinder(MazeGrid mazeGrid)
    {
        grid = mazeGrid;
    }

    public List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal)
    {
        var result = new List<Vector2Int>();
        if (!grid.IsWalkable(start) || !grid.IsWalkable(goal))
            return result;

        var open = new List<Vector2Int> { start };
        var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        var gScore = new Dictionary<Vector2Int, int> { [start] = 0 };
        var fScore = new Dictionary<Vector2Int, int> { [start] = Heuristic(start, goal) };
        var closed = new HashSet<Vector2Int>();
        Vector2Int[] directions =
        {
            Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left
        };

        while (open.Count > 0)
        {
            int bestIndex = 0;
            for (int i = 1; i < open.Count; i++)
                if (fScore[open[i]] < fScore[open[bestIndex]])
                    bestIndex = i;

            Vector2Int current = open[bestIndex];
            if (current == goal)
            {
                while (cameFrom.TryGetValue(current, out Vector2Int previous))
                {
                    result.Add(current);
                    current = previous;
                }
                result.Reverse();
                return result;
            }

            open.RemoveAt(bestIndex);
            closed.Add(current);
            foreach (Vector2Int direction in directions)
            {
                Vector2Int neighbour = current + direction;
                if (closed.Contains(neighbour) || !grid.IsWalkable(neighbour))
                    continue;

                int tentative = gScore[current] + 1;
                if (gScore.TryGetValue(neighbour, out int known) && tentative >= known)
                    continue;

                cameFrom[neighbour] = current;
                gScore[neighbour] = tentative;
                fScore[neighbour] = tentative + Heuristic(neighbour, goal);
                if (!open.Contains(neighbour))
                    open.Add(neighbour);
            }
        }
        return result;
    }

    private static int Heuristic(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }
}
