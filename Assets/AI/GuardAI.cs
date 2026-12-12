using UnityEngine;

public sealed class GuardAI : GridAgent
{
    private enum State { Patrol, Investigate, Chase, Search }

    [SerializeField] private Transform[] patrolWaypoints;
    private State state;
    private int patrolIndex;
    private Vector2Int investigateTarget;
    private float stateTimer;
    private bool alarmActive;
    private IDamageable damageable;
    private SpriteRenderer spriteRenderer;

    public override bool Initialize(MazeGrid maze, Transform playerTransform)
    {
        if (patrolWaypoints == null || patrolWaypoints.Length == 0 || playerTransform == null ||
            GetComponent<SpriteRenderer>() == null || playerTransform.GetComponent<IDamageable>() == null)
        {
            Debug.LogError("Assign patrol waypoints and a SpriteRenderer; the player must implement IDamageable.", this);
            return false;
        }
        foreach (Transform waypoint in patrolWaypoints)
            if (waypoint == null || !maze.IsWalkable(maze.WorldToCell(waypoint.position)))
            {
                Debug.LogError("Assign each GuardAI waypoint to a walkable maze cell.", this);
                return false;
            }

        grid = maze;
        player = playerTransform;
        damageable = playerTransform.GetComponent<IDamageable>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        pathfinder = new AStarPathfinder(maze);
        transform.position = grid.CellToWorld(grid.GuardStart);
        speed = 2.7f;
        state = State.Patrol;
        UpdateColor();
        path.Clear();
        RecalculatePath(grid.WorldToCell(patrolWaypoints[patrolIndex].position));
        GameEvents.NoiseMade += OnNoise;
        GameEvents.AlarmRaised += OnAlarm;
        return true;
    }

    private void OnDestroy()
    {
        GameEvents.NoiseMade -= OnNoise;
        GameEvents.AlarmRaised -= OnAlarm;
    }

    public override void ResetAgent()
    {
        alarmActive = false;
        patrolIndex = 0;
        stateTimer = 0f;
        state = State.Patrol;
        UpdateColor();
        transform.position = grid.CellToWorld(grid.GuardStart);
        RecalculatePath(grid.WorldToCell(patrolWaypoints[patrolIndex].position));
    }

    private void Update()
    {
        if (player == null || !ArcadeGameFlow.IsPlaying)
            return;

        Vector2Int playerCell = grid.WorldToCell(player.position);
        bool seesPlayer = Vector2.Distance(transform.position, player.position) <= 5.2f &&
                          HasClearLine(grid.WorldToCell(transform.position), playerCell);

        if (seesPlayer || alarmActive)
        {
            ChangeState(State.Chase);
        }
        else if (state == State.Chase)
        {
            ChangeState(State.Search);
            stateTimer = 3.2f;
        }
        else if (state == State.Search)
        {
            stateTimer -= Time.deltaTime;
            if (stateTimer <= 0f)
                ChangeState(State.Patrol);
        }

        repathTimer -= Time.deltaTime;
        switch (state)
        {
            case State.Patrol:
                FollowPath(Time.deltaTime);
                if (path.Count == 0)
                {
                    patrolIndex = (patrolIndex + 1) % patrolWaypoints.Length;
                    RecalculatePath(grid.WorldToCell(patrolWaypoints[patrolIndex].position));
                }
                break;
            case State.Investigate:
                FollowPath(Time.deltaTime);
                if (Vector2.Distance(transform.position, grid.CellToWorld(investigateTarget)) < 0.15f)
                {
                    ChangeState(State.Search);
                    stateTimer = 2.6f;
                }
                break;
            case State.Chase:
                if (repathTimer <= 0f)
                {
                    RecalculatePath(playerCell);
                    repathTimer = 0.55f;
                }
                FollowPath(Time.deltaTime);
                break;
            case State.Search:
                if (path.Count > 0)
                    FollowPath(Time.deltaTime);
                else if (stateTimer > 0f)
                    stateTimer -= Time.deltaTime;
                break;
        }

        if (Vector2.Distance(transform.position, player.position) < 0.48f)
            damageable?.TakeDamage();
    }

    private void ChangeState(State next)
    {
        if (state == next)
            return;
        state = next;
        UpdateColor();
        path.Clear();
        repathTimer = 0f;
        GameEvents.RaiseAgentStateChanged();
    }

    private void OnNoise(Vector2 position)
    {
        if (state == State.Chase)
            return;
        investigateTarget = grid.ClosestWalkableCell(grid.WorldToCell(position));
        ChangeState(State.Investigate);
        RecalculatePath(investigateTarget);
    }

    private void OnAlarm()
    {
        alarmActive = true;
    }

    private void UpdateColor()
    {
        if (spriteRenderer == null)
            return;
        switch (state)
        {
            case State.Patrol: spriteRenderer.color = new Color(1f, 0.23f, 0.38f); break;
            case State.Investigate: spriteRenderer.color = new Color(1f, 0.65f, 0.18f); break;
            case State.Chase: spriteRenderer.color = Color.red; break;
            case State.Search: spriteRenderer.color = new Color(0.7f, 0.3f, 1f); break;
        }
    }

    private bool HasClearLine(Vector2Int from, Vector2Int to)
    {
        int steps = Mathf.Max(Mathf.Abs(to.x - from.x), Mathf.Abs(to.y - from.y));
        for (int i = 1; i < steps; i++)
        {
            Vector2 point = Vector2.Lerp(from, to, i / (float)steps);
            if (!grid.IsWalkable(new Vector2Int(Mathf.RoundToInt(point.x), Mathf.RoundToInt(point.y))))
                return false;
        }
        return true;
    }
}
