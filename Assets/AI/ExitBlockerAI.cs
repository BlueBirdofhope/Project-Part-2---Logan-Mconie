using UnityEngine;

public sealed class ExitBlockerAI : GridAgent
{
    private enum State { Waiting, Responding, Blocking, Returning }

    private State state;
    private Vector2Int blockedCell;
    private float blockTimer;
    private SpriteRenderer spriteRenderer;

    public override bool Initialize(MazeGrid maze, Transform playerTransform)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (playerTransform == null || spriteRenderer == null)
        {
            Debug.LogError("Assign a player and SpriteRenderer to ExitBlockerAI.", this);
            return false;
        }

        grid = maze;
        player = playerTransform;
        pathfinder = new AStarPathfinder(maze);
        transform.position = grid.CellToWorld(grid.ResponderStart);
        GameEvents.AlarmRaised += RespondToAlarm;
        ChangeState(State.Waiting);
        return true;
    }

    private void OnDestroy()
    {
        GameEvents.AlarmRaised -= RespondToAlarm;
    }

    public override void ResetAgent()
    {
        if (state == State.Blocking)
            grid.Unblock(blockedCell);
        state = State.Waiting;
        blockTimer = 0f;
        path.Clear();
        transform.position = grid.CellToWorld(grid.ResponderStart);
        if (spriteRenderer != null)
            spriteRenderer.color = new Color(1f, 0.45f, 0.15f);
    }

    private void Update()
    {
        if (!ArcadeGameFlow.IsPlaying)
            return;

        if (state == State.Responding)
        {
            FollowPath(Time.deltaTime);
            if (path.Count == 0)
            {
                blockedCell = grid.WorldToCell(transform.position);
                if (grid.BlockTemporarily(blockedCell))
                {
                    ChangeState(State.Blocking);
                    blockTimer = 4f;
                }
                else
                {
                    ChangeState(State.Returning);
                    RecalculatePath(grid.ResponderStart);
                }
            }
        }
        else if (state == State.Blocking)
        {
            blockTimer -= Time.deltaTime;
            if (blockTimer <= 0f)
            {
                grid.Unblock(blockedCell);
                ChangeState(State.Returning);
                RecalculatePath(grid.ResponderStart);
            }
        }
        else if (state == State.Returning)
        {
            FollowPath(Time.deltaTime);
            if (path.Count == 0)
                ChangeState(State.Waiting);
        }
    }

    private void RespondToAlarm()
    {
        if (state != State.Waiting)
            return;

        Vector2Int target = grid.ClosestWalkableCell(grid.ExitCell + Vector2Int.left);
        RecalculatePath(target);
        ChangeState(State.Responding);
    }

    private void ChangeState(State next)
    {
        if (state == next)
            return;
        state = next;
        if (spriteRenderer != null)
        {
            if (next == State.Responding || next == State.Blocking)
                spriteRenderer.color = new Color(1f, 0.15f, 0.1f);
            else
                spriteRenderer.color = new Color(1f, 0.45f, 0.15f);
        }
        GameEvents.RaiseAgentStateChanged();
    }
}
