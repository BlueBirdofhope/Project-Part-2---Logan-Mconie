using UnityEngine;

public sealed class PlayerController : MonoBehaviour, IDamageable
{
    private MazeGrid grid;
    private IInteractable interactable;
    private InputReader input;
    private Vector2Int direction;
    private Vector2Int bufferedDirection;
    private Vector3 destination;
    private float speed;
    private float noiseTimer;

    public void Initialize(MazeGrid maze, InputReader inputReader, float moveSpeed)
    {
        grid = maze;
        interactable = maze;
        input = inputReader;
        speed = moveSpeed;
        destination = transform.position;
        ResetPlayer();
    }

    public void ResetPlayer()
    {
        direction = Vector2Int.zero;
        bufferedDirection = Vector2Int.zero;
        transform.position = grid.CellToWorld(grid.PlayerStart);
        destination = transform.position;
        noiseTimer = 0f;
    }

    private void Update()
    {
        if (!ArcadeGameFlow.IsPlaying)
            return;

        Vector2 move = input.ReadMove();
        if (move != Vector2.zero)
            OnMove(move);

        if (Vector3.Distance(transform.position, destination) < 0.035f)
        {
            transform.position = destination;
            Vector2Int cell = grid.WorldToCell(transform.position);
            if (bufferedDirection != Vector2Int.zero && grid.IsWalkable(cell + bufferedDirection))
                direction = bufferedDirection;

            if (direction == Vector2Int.zero || !grid.IsWalkable(cell + direction))
                direction = Vector2Int.zero;
            else
                destination = grid.CellToWorld(cell + direction);

            if (interactable.Interact(gameObject))
            {
                ArcadeGameFlow.AddScore(10);
                GameEvents.RaisePelletCollected();
            }

            if (cell == grid.ExitCell)
                GameEvents.RaiseGameWon();
        }

        transform.position = Vector3.MoveTowards(transform.position, destination, speed * Time.deltaTime);
        if (direction != Vector2Int.zero)
        {
            noiseTimer -= Time.deltaTime;
            if (noiseTimer <= 0f)
            {
                GameEvents.RaiseNoise(transform.position);
                noiseTimer = 1.1f;
            }
        }
    }

    private void OnMove(Vector2 value)
    {
        if (Mathf.Abs(value.x) > Mathf.Abs(value.y))
            bufferedDirection = value.x < 0f ? Vector2Int.left : Vector2Int.right;
        else if (Mathf.Abs(value.y) > 0.2f)
            bufferedDirection = value.y < 0f ? Vector2Int.down : Vector2Int.up;
    }

    public void TakeDamage()
    {
        GameEvents.RaisePlayerCaught();
    }
}
