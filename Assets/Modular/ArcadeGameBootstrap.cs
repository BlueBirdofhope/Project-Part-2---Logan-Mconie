using UnityEngine;

public sealed class ArcadeGameBootstrap : MonoBehaviour
{
    [SerializeField] private MazeGrid maze;
    [SerializeField] private PlayerController player;
    [SerializeField] private GuardAI guard;
    [SerializeField] private SecurityCameraAI securityCamera;
    [SerializeField] private ExitBlockerAI exitBlocker;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private ArcadeGameFlow gameFlow;
    [SerializeField] private GameUI gameUI;
    [SerializeField] private GameFeedback gameFeedback;

    private void Awake()
    {
        if (maze == null || player == null || guard == null || securityCamera == null ||
            exitBlocker == null || inputReader == null || gameFlow == null ||
            gameUI == null || gameFeedback == null)
        {
            Debug.LogError("Assign the maze, player, AI, input, game flow, UI, and feedback references on ArcadeGameBootstrap.", this);
            enabled = false;
            return;
        }

        if (!maze.Initialize())
        {
            enabled = false;
            return;
        }

        inputReader.Initialize();
        player.Initialize(maze, inputReader, 5f);
        if (!guard.Initialize(maze, player.transform) ||
            !securityCamera.Initialize(maze, player.transform) ||
            !exitBlocker.Initialize(maze, player.transform))
        {
            enabled = false;
            return;
        }

        if (!gameFlow.Initialize(maze, player, guard, securityCamera, exitBlocker, inputReader, gameUI))
        {
            enabled = false;
            return;
        }

        if (!gameFeedback.Initialize(player.transform))
        {
            enabled = false;
            return;
        }
    }
}
