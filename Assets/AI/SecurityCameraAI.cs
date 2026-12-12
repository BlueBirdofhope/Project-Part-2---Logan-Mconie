using UnityEngine;

public sealed class SecurityCameraAI : GridAgent
{
    private enum State { Sweep, Detect, Alarm, Cooldown }

    private State state;
    private float stateTimer;
    private bool alarmSent;
    private SpriteRenderer spriteRenderer;

    public override bool Initialize(MazeGrid maze, Transform playerTransform)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (playerTransform == null || spriteRenderer == null)
        {
            Debug.LogError("Assign a player and SpriteRenderer to SecurityCameraAI.", this);
            return false;
        }

        grid = maze;
        player = playerTransform;
        pathfinder = new AStarPathfinder(maze);
        transform.position = grid.CellToWorld(grid.CameraCell);
        state = State.Sweep;
        stateTimer = 1.8f;
        return true;
    }

    public override void ResetAgent()
    {
        transform.position = grid.CellToWorld(grid.CameraCell);
        state = State.Sweep;
        stateTimer = 1.8f;
        alarmSent = false;
        if (spriteRenderer != null)
            spriteRenderer.color = new Color(0.25f, 0.85f, 1f);
    }

    private void Update()
    {
        if (player == null || !ArcadeGameFlow.IsPlaying)
            return;

        float distance = Vector2.Distance(transform.position, player.position);
        bool seesPlayer = distance < 4.3f && HasClearLine(grid.WorldToCell(transform.position), grid.WorldToCell(player.position));
        stateTimer -= Time.deltaTime;

        if (seesPlayer && state != State.Alarm && state != State.Cooldown)
        {
            ChangeState(State.Detect);
            if (stateTimer <= 0f)
            {
                ChangeState(State.Alarm);
                stateTimer = 4f;
                if (!alarmSent)
                {
                    alarmSent = true;
                    GameEvents.RaiseAlarm();
                }
            }
        }
        else if (state == State.Detect && !seesPlayer)
        {
            ChangeState(State.Sweep);
            stateTimer = 2f;
        }

        if ((state == State.Alarm || state == State.Sweep) && stateTimer <= 0f)
        {
            ChangeState(state == State.Alarm ? State.Cooldown : State.Sweep);
            stateTimer = state == State.Cooldown ? 3f : 2f;
            if (state == State.Cooldown)
                alarmSent = false;
        }
        else if (state == State.Cooldown && stateTimer <= 0f)
        {
            ChangeState(State.Sweep);
            stateTimer = 2f;
        }

        float sweep = Mathf.Sin(Time.time * 2.5f) * 55f;
        transform.rotation = Quaternion.Euler(0f, 0f, sweep);
    }

    private void ChangeState(State next)
    {
        if (state == next)
            return;
        state = next;
        if (spriteRenderer != null)
        {
            switch (state)
            {
                case State.Sweep: spriteRenderer.color = new Color(0.25f, 0.85f, 1f); break;
                case State.Detect: spriteRenderer.color = Color.yellow; break;
                case State.Alarm: spriteRenderer.color = Color.red; break;
                case State.Cooldown: spriteRenderer.color = Color.gray; break;
            }
        }
        GameEvents.RaiseAgentStateChanged();
    }

    private bool HasClearLine(Vector2Int from, Vector2Int to)
    {
        int steps = Mathf.Max(Mathf.Abs(to.x - from.x), Mathf.Abs(to.y - from.y));
        if (steps == 0)
            return true;
        for (int i = 1; i < steps; i++)
        {
            Vector2 point = Vector2.Lerp(from, to, i / (float)steps);
            if (!grid.IsWalkable(new Vector2Int(Mathf.RoundToInt(point.x), Mathf.RoundToInt(point.y))))
                return false;
        }
        return true;
    }
}
